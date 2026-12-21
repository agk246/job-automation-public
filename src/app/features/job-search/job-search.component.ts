import { Component, inject, signal, computed, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { JobService } from '../../core/services/job.service';
import { SettingsService } from '../../core/services/settings.service';
import { JobSearchStateService, JobRow } from '../../core/services/job-search-state.service';

@Component({
  selector: 'app-job-search',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <div class="job-search">
      <div class="page-header">
        <h1>Find Jobs</h1>
        <p class="subtitle">Search LinkedIn for matching jobs and apply with one click.</p>
      </div>

      <!-- ── Search Form ──────────────────────────────────────────────── -->
      <form [formGroup]="searchForm" (ngSubmit)="search()" class="search-card">
        <div class="form-grid">
          <div class="field field--wide">
            <label>Keywords</label>
            <input formControlName="keywords" placeholder="e.g. Angular Developer, React Engineer" />
          </div>
          <div class="field">
            <label>Location</label>
            <input formControlName="location" placeholder="e.g. New York, Remote" />
          </div>
          <div class="field">
            <label>Experience Level</label>
            <select formControlName="experienceLevel">
              <option value="">Any Level</option>
              <option value="1">Internship</option>
              <option value="2">Entry Level</option>
              <option value="3">Associate</option>
              <option value="4">Mid-Senior</option>
              <option value="5">Director</option>
              <option value="6">Executive</option>
            </select>
          </div>
          <div class="field">
            <label>Date Posted</label>
            <select formControlName="datePosted">
              <option value="">Any Time</option>
              <option value="r86400">Past 24 Hours</option>
              <option value="r604800">Past Week</option>
              <option value="r2592000">Past Month</option>
            </select>
          </div>
          <div class="field">
            <label>Max Results</label>
            <input type="number" formControlName="maxApplications" min="1" max="100" placeholder="25" />
          </div>
          <div class="field field--wide">
            <label>Blacklisted Companies <span class="hint-badge">comma-separated</span></label>
            <input formControlName="blacklist" placeholder="e.g. TechCorp, SpamRecruiter Inc." />
          </div>
          <div class="field field--checkbox">
            <label class="checkbox-label">
              <input type="checkbox" formControlName="remote" />
              Remote Only
            </label>
          </div>
          <div class="field field--checkbox">
            <label class="checkbox-label">
              <input type="checkbox" formControlName="localOnly" />
              Use saved jobs
            </label>
          </div>
          <div class="field field--checkbox">
            <label class="checkbox-label">
              <input type="checkbox" formControlName="easyApplyOnly" />
              Easy Apply only
            </label>
          </div>
        </div>

        @if (searchForm.get('localOnly')?.value) {
          <div class="source-badge source-badge--local">
            📁 Will search your locally saved jobs — no LinkedIn connection needed
          </div>
        } @else {
          <div class="source-badge source-badge--linkedin">
            🔗 Will fetch fresh jobs from LinkedIn and save them
          </div>
        }

        <div class="form-actions">
          <button type="submit" class="btn-primary"
                  [disabled]="(!searchForm.get('localOnly')?.value && !searchForm.get('keywords')?.value?.trim()) || searchState() === 'searching'">
            @if (searchState() === 'searching') {
              <span class="spinner"></span>
              {{ searchForm.get('localOnly')?.value ? 'Loading saved jobs...' : 'Searching LinkedIn...' }}
            } @else {
              {{ searchForm.get('localOnly')?.value ? '📁 Search Saved Jobs' : '🔍 Search LinkedIn' }}
            }
          </button>

          @if (easyApplyJobs().length > 0) {
            <button type="button" class="btn-apply-all"
                    [disabled]="batchState() === 'running'"
                    (click)="applyAllEasyApply()">
              @if (batchState() === 'running') {
                <span class="spinner spinner--dark"></span> Applying...
              } @else {
                ⚡ Apply All Easy Apply ({{ easyApplyJobs().length }})
              }
            </button>
          }
        </div>
      </form>

      <!-- ── Error banner ─────────────────────────────────────────────── -->
      @if (searchState() === 'error') {
        <div class="banner banner--error">
          @if (lastSearchWasLocal()) {
            ❌ Failed to load saved jobs — make sure the API is running.
          } @else {
            ❌ LinkedIn search failed — make sure the API and LinkedIn session are active.
          }
        </div>
      }

      <!-- ── Session-expired banner ─────────────────────────────────── -->
      @if (sessionExpired() && searchState() === 'done') {
        <div class="banner banner--warn">
          ⚠️ Your LinkedIn session has expired. Go to
          <a routerLink="/settings" class="banner__link">Settings → Job Platforms</a>
          and reconnect your LinkedIn account to search for fresh jobs.
          Showing results from your saved jobs instead.
        </div>
      }

      <!-- ── Skeleton loader ──────────────────────────────────────────── -->
      @if (searchState() === 'searching') {
        <div class="skeleton-table">
          @for (i of [1,2,3,4,5]; track i) {
            <div class="skeleton-row"></div>
          }
        </div>
      }

      <!-- ── Results Table ────────────────────────────────────────────── -->
      @if (searchState() === 'done') {
        @if (jobs().length === 0) {
          <div class="empty-state">
            <div class="empty-icon">🔎</div>
            <p>No jobs found. Try different keywords or broaden your filters.</p>
          </div>
        } @else {
          <div class="results-bar">
            <span class="results-count">{{ jobs().length }} jobs found</span>
            @if (batchState() === 'done') {
              <span class="batch-done">✅ Batch apply complete</span>
            }
          </div>

          <div class="table-wrap">
            <table class="results-table">
              <thead>
                <tr>
                  <th></th>
                  <th>Company</th>
                  <th>Role</th>
                  <th>Location</th>
                  <th>Type</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                @for (job of jobs(); track job.id) {
                  <tr [class.row--applied]="job.applyState === 'applied'"
                      [class.row--skipped]="job.applyState === 'skipped'"
                      [class.row--error]="job.applyState === 'error'"
                      [class.row--expanded]="job.expanded">
                    <td class="cell-expand">
                      <button class="btn-expand" (click)="toggleDetails(job)"
                              [title]="job.expanded ? 'Hide details' : 'Show details'">
                        {{ job.expanded ? '▲' : '▼' }}
                      </button>
                    </td>
                    <td class="cell-company">
                      <a [href]="job.url" target="_blank" rel="noopener" class="company-link">
                        {{ job.company }} ↗
                      </a>
                      @if (job.seniorityLevel) {
                        <div class="meta-tag">{{ job.seniorityLevel }}</div>
                      }
                      @if (job.applicantCount) {
                        <div class="meta-tag meta-tag--muted">{{ job.applicantCount }} applicants</div>
                      }
                    </td>
                    <td class="cell-role">
                      {{ job.title }}
                    </td>
                    <td class="cell-location">{{ job.location }}</td>
                    <td class="cell-type">
                      @if (job.easyApply) {
                        <span class="badge badge--easy">⚡ Easy Apply</span>
                      } @else {
                        <span class="badge badge--ext">External</span>
                      }
                      @if (job.employmentType) {
                        <div class="emp-type">{{ job.employmentType }}</div>
                      }
                    </td>
                    <td class="cell-status">
                      @switch (job.applyState) {
                        @case ('applying') { <span class="status status--applying"><span class="spinner spinner--sm spinner--dark"></span> Applying</span> }
                        @case ('applied')  { <span class="status status--applied">✅ Applied</span> }
                        @case ('skipped')  { <span class="status status--skipped">⏭ Skipped</span> }
                        @case ('error')    { <span class="status status--error" [title]="job.applyMessage">❌ Error</span> }
                        @default           { <span class="status status--idle">—</span> }
                      }
                    </td>
                    <td class="cell-action">
                      @if (job.easyApply && job.applyState === 'idle') {
                        <button class="btn-apply"
                                [disabled]="job.applyState !== 'idle'"
                                (click)="applyOne(job)">
                          Apply
                        </button>
                      }
                      <button class="btn-view"
                              [disabled]="job.opening"
                              (click)="openInBrowser(job)">
                        @if (job.opening) {
                          <span class="spinner spinner--sm spinner--dark"></span>
                        } @else {
                          View →
                        }
                      </button>
                    </td>
                  </tr>

                  @if (job.expanded) {
                    <tr class="detail-row">
                      <td colspan="7">
                        <div class="detail-panel">
                          @if (!job.description && !job.rolesAndResponsibilities && !job.requiredSkills && !job.niceToHaveSkills && !job.benefits) {
                            <div class="no-description">
                              <span class="no-description__icon">📄</span>
                              <span>No description available for this job. <a [href]="job.url" target="_blank" rel="noopener" class="no-description__link">View on job board ↗</a></span>
                            </div>
                          } @else {
                            @if (job.description) {
                              <div class="detail-section">
                                <div class="detail-heading-row">
                                  <h4 class="detail-heading">Full Description</h4>
                                  <button class="btn-copy-section" (click)="copySection(job.id + '_desc', job.description!)">
                                    {{ copiedSection() === job.id + '_desc' ? '✅ Copied!' : '📋 Copy' }}
                                  </button>
                                </div>
                                <pre class="detail-text">{{ job.description }}</pre>
                              </div>
                            }
                            <div class="detail-grid">
                              @if (job.rolesAndResponsibilities) {
                                <div class="detail-card">
                                  <div class="detail-heading-row">
                                    <h4 class="detail-heading">Roles & Responsibilities</h4>
                                    <button class="btn-copy-section" (click)="copySection(job.id + '_roles', job.rolesAndResponsibilities!)">
                                      {{ copiedSection() === job.id + '_roles' ? '✅ Copied!' : '📋 Copy' }}
                                    </button>
                                  </div>
                                  <pre class="detail-text">{{ job.rolesAndResponsibilities }}</pre>
                                </div>
                              }
                              @if (job.requiredSkills) {
                                <div class="detail-card">
                                  <div class="detail-heading-row">
                                    <h4 class="detail-heading">Required Skills / Qualifications</h4>
                                    <button class="btn-copy-section" (click)="copySection(job.id + '_skills', job.requiredSkills!)">
                                      {{ copiedSection() === job.id + '_skills' ? '✅ Copied!' : '📋 Copy' }}
                                    </button>
                                  </div>
                                  <pre class="detail-text">{{ job.requiredSkills }}</pre>
                                </div>
                              }
                              @if (job.niceToHaveSkills) {
                                <div class="detail-card">
                                  <div class="detail-heading-row">
                                    <h4 class="detail-heading">Nice to Have</h4>
                                    <button class="btn-copy-section" (click)="copySection(job.id + '_nice', job.niceToHaveSkills!)">
                                      {{ copiedSection() === job.id + '_nice' ? '✅ Copied!' : '📋 Copy' }}
                                    </button>
                                  </div>
                                  <pre class="detail-text">{{ job.niceToHaveSkills }}</pre>
                                </div>
                              }
                              @if (job.benefits) {
                                <div class="detail-card">
                                  <div class="detail-heading-row">
                                    <h4 class="detail-heading">Benefits & Perks</h4>
                                    <button class="btn-copy-section" (click)="copySection(job.id + '_benefits', job.benefits!)">
                                      {{ copiedSection() === job.id + '_benefits' ? '✅ Copied!' : '📋 Copy' }}
                                    </button>
                                  </div>
                                  <pre class="detail-text">{{ job.benefits }}</pre>
                                </div>
                              }
                            </div>
                            @if (job.companyIndustry) {
                              <div class="detail-meta">
                                <span class="meta-chip">Industry: {{ job.companyIndustry }}</span>
                              </div>
                            }
                          }
                        </div>
                      </td>
                    </tr>
                  }
                }
              </tbody>
            </table>
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .job-search { max-width: 1000px; }
    .page-header { margin-bottom: 1.5rem; }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #1e1e2e; }
    .subtitle { margin: 0; color: #888; font-size: 0.875rem; }

    /* ── Search card ── */
    .search-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.5rem; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0.875rem; margin-bottom: 1rem; }
    .field { display: flex; flex-direction: column; gap: 0.3rem; }
    .field--wide { grid-column: span 2; }
    .field--checkbox { justify-content: flex-end; padding-bottom: 0.1rem; }
    label { font-size: 0.78rem; font-weight: 600; color: #555; text-transform: uppercase; letter-spacing: 0.04em; }
    input, select { padding: 0.6rem 0.8rem; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.875rem; background: #fafafa; }
    input:focus, select:focus { outline: none; border-color: #6366f1; background: #fff; box-shadow: 0 0 0 3px rgba(99,102,241,0.1); }
    .hint-badge { background: #f3f4f6; color: #888; font-size: 0.68rem; padding: 0.1rem 0.4rem; border-radius: 4px; font-weight: 500; text-transform: none; letter-spacing: 0; margin-left: 0.3rem; }
    .checkbox-label { display: flex; align-items: center; gap: 0.5rem; font-size: 0.875rem; font-weight: 500; color: #444; text-transform: none; letter-spacing: 0; cursor: pointer; }
    .checkbox-label input[type="checkbox"] { width: 16px; height: 16px; accent-color: #6366f1; }

    .source-badge { font-size: 0.8rem; padding: 0.4rem 0.75rem; border-radius: 6px; margin-bottom: 0.875rem; font-weight: 500; }
    .source-badge--local    { background: #f0fdf4; border: 1px solid #bbf7d0; color: #166534; }
    .source-badge--linkedin { background: #eff6ff; border: 1px solid #bfdbfe; color: #1d4ed8; }

    .form-actions { display: flex; gap: 0.75rem; align-items: center; flex-wrap: wrap; }
    .btn-primary { padding: 0.65rem 1.5rem; background: #6366f1; color: #fff; border: none; border-radius: 7px; font-size: 0.9rem; font-weight: 600; cursor: pointer; display: flex; align-items: center; gap: 0.5rem; transition: background 0.15s; }
    .btn-primary:hover:not(:disabled) { background: #4f46e5; }
    .btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }
    .btn-apply-all { padding: 0.65rem 1.25rem; background: #059669; color: #fff; border: none; border-radius: 7px; font-size: 0.875rem; font-weight: 600; cursor: pointer; display: flex; align-items: center; gap: 0.5rem; transition: background 0.15s; }
    .btn-apply-all:hover:not(:disabled) { background: #047857; }
    .btn-apply-all:disabled { opacity: 0.6; cursor: not-allowed; }

    /* ── Banner ── */
    .banner { padding: 0.75rem 1rem; border-radius: 8px; font-size: 0.875rem; margin-bottom: 1rem; }
    .banner--error { background: #fef2f2; border: 1px solid #fecaca; color: #991b1b; }
    .banner--warn  { background: #fffbeb; border: 1px solid #fde68a; color: #92400e; }
    .banner__link  { color: inherit; font-weight: 700; text-decoration: underline; }

    /* ── Skeleton ── */
    .skeleton-table { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1rem; display: flex; flex-direction: column; gap: 0.5rem; }
    .skeleton-row { height: 44px; background: linear-gradient(90deg, #f0f0f0 25%, #e8e8e8 50%, #f0f0f0 75%); background-size: 200% 100%; animation: shimmer 1.2s infinite; border-radius: 6px; }
    @keyframes shimmer { 0% { background-position: 200% 0; } 100% { background-position: -200% 0; } }

    /* ── Results bar ── */
    .results-bar { display: flex; align-items: center; gap: 1rem; margin-bottom: 0.75rem; }
    .results-count { font-size: 0.85rem; color: #888; }
    .batch-done { font-size: 0.85rem; color: #059669; font-weight: 600; }

    /* ── Table ── */
    .table-wrap { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); overflow: hidden; }
    .results-table { width: 100%; border-collapse: collapse; font-size: 0.875rem; }
    .results-table thead { background: #f8f8fb; }
    .results-table th { padding: 0.75rem 1rem; text-align: left; font-size: 0.72rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.05em; border-bottom: 1px solid #e5e7eb; }
    .results-table td { padding: 0.75rem 1rem; border-bottom: 1px solid #f3f4f6; vertical-align: middle; }
    .results-table tr:last-child td { border-bottom: none; }
    .results-table tr:hover:not(.detail-row) { background: #fafafa; }

    .row--applied { background: #f0fdf4 !important; }
    .row--skipped { background: #fffbeb !important; }
    .row--error   { background: #fef2f2 !important; }
    .row--expanded td { border-bottom: none; }

    .cell-expand { width: 36px; padding: 0.75rem 0.25rem 0.75rem 0.75rem !important; }
    .btn-expand { background: none; border: 1px solid #e5e7eb; border-radius: 4px; padding: 0.15rem 0.4rem; font-size: 0.7rem; color: #888; cursor: pointer; line-height: 1; }
    .btn-expand:hover { border-color: #6366f1; color: #6366f1; }

    .cell-company { min-width: 140px; }
    .company-link { color: #6366f1; text-decoration: none; font-weight: 600; font-size: 0.85rem; }
    .company-link:hover { text-decoration: underline; }
    .meta-tag { font-size: 0.68rem; color: #888; margin-top: 2px; }
    .meta-tag--muted { color: #aaa; }
    .cell-role { font-weight: 500; color: #1e1e2e; max-width: 260px; }
    .emp-type { font-size: 0.68rem; color: #666; margin-top: 3px; }
    .cell-location { color: #666; font-size: 0.82rem; }

    /* ── Detail panel ── */
    .detail-row td { padding: 0 !important; background: #f8f8fb; border-bottom: 1px solid #e5e7eb !important; }
    .detail-panel { padding: 1rem 1.25rem 1.25rem; animation: fadeIn 0.15s ease; }
    .no-description { display: flex; align-items: center; gap: 0.6rem; padding: 0.75rem 1rem; background: #fffbeb; border: 1px solid #fde68a; border-radius: 8px; font-size: 0.85rem; color: #92400e; }
    .no-description__icon { font-size: 1.1rem; }
    .no-description__link { color: #92400e; font-weight: 600; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(-4px); } to { opacity: 1; transform: none; } }
    .detail-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(340px, 1fr)); gap: 1rem; margin-top: 0.75rem; }
    .detail-card { background: #fff; border: 1px solid #e5e7eb; border-radius: 8px; padding: 0.875rem; }
    .detail-section { margin-bottom: 0.75rem; }
    .detail-heading-row { display: flex; align-items: center; justify-content: space-between; margin-bottom: 0.4rem; }
    .detail-heading { margin: 0; font-size: 0.75rem; font-weight: 700; color: #6366f1; text-transform: uppercase; letter-spacing: 0.06em; }
    .btn-copy-section { padding: 0.15rem 0.55rem; background: #f3f4f6; border: 1px solid #e5e7eb; border-radius: 4px; font-size: 0.68rem; font-weight: 600; color: #555; cursor: pointer; white-space: nowrap; transition: all 0.12s; }
    .btn-copy-section:hover { background: #ede9fe; border-color: #6366f1; color: #4f46e5; }
    .detail-text { margin: 0; font-size: 0.8rem; color: #444; line-height: 1.55; white-space: pre-wrap; word-break: break-word; font-family: inherit; max-height: 260px; overflow-y: auto; }
    .detail-meta { margin-top: 0.75rem; display: flex; gap: 0.5rem; flex-wrap: wrap; }
    .meta-chip { background: #ede9fe; color: #5b21b6; font-size: 0.72rem; padding: 0.2rem 0.6rem; border-radius: 99px; font-weight: 600; }

    .badge { padding: 0.2rem 0.55rem; border-radius: 99px; font-size: 0.72rem; font-weight: 700; white-space: nowrap; }
    .badge--easy { background: #dbeafe; color: #1e40af; }
    .badge--ext  { background: #f3f4f6; color: #666; }

    .status { font-size: 0.8rem; font-weight: 600; display: flex; align-items: center; gap: 0.35rem; white-space: nowrap; }
    .status--idle    { color: #bbb; }
    .status--applying{ color: #6366f1; }
    .status--applied { color: #059669; }
    .status--skipped { color: #d97706; }
    .status--error   { color: #dc2626; cursor: help; }

    .btn-apply { padding: 0.35rem 0.85rem; background: #6366f1; color: #fff; border: none; border-radius: 5px; font-size: 0.8rem; font-weight: 600; cursor: pointer; transition: background 0.15s; }
    .btn-apply:hover:not(:disabled) { background: #4f46e5; }
    .btn-apply:disabled { opacity: 0.5; cursor: not-allowed; }
    .btn-view { padding: 0.35rem 0.85rem; border: 1px solid #e5e7eb; border-radius: 5px; font-size: 0.8rem; color: #555; background: #fff; cursor: pointer; display: inline-flex; align-items: center; gap: 0.3rem; transition: all 0.15s; }
    .btn-view:hover:not(:disabled) { border-color: #6366f1; color: #6366f1; }
    .btn-view:disabled { opacity: 0.6; cursor: not-allowed; }

    .empty-state { text-align: center; padding: 4rem 2rem; color: #aaa; background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); }
    .empty-icon { font-size: 2.5rem; margin-bottom: 0.75rem; }
    .empty-state p { margin: 0; color: #888; font-size: 0.9rem; }

    .spinner { display: inline-block; width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.35); border-top-color: currentColor; border-radius: 50%; animation: spin 0.7s linear infinite; }
    .spinner--sm { width: 11px; height: 11px; }
    .spinner--dark { border-color: rgba(0,0,0,0.12); border-top-color: #555; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `],
})
export class JobSearchComponent implements OnInit, OnDestroy {
  private readonly fb              = inject(FormBuilder);
  private readonly jobService      = inject(JobService);
  private readonly settingsService = inject(SettingsService);
  readonly state                   = inject(JobSearchStateService);

  // Delegate signals to the singleton service so state survives navigation
  readonly jobs               = this.state.jobs;
  readonly searchState        = this.state.searchState;
  readonly batchState         = this.state.batchState;
  readonly lastSearchWasLocal = this.state.lastSearchWasLocal;
  readonly copiedSection      = signal<string | null>(null);

  readonly sessionExpired  = this.state.sessionExpired;

  readonly easyApplyJobs = computed(() =>
    this.state.jobs().filter(j => j.easyApply && j.applyState === 'idle')
  );

  readonly searchForm = this.fb.group({
    keywords:        [''],
    location:        [''],
    experienceLevel: [''],
    datePosted:      [''],
    maxApplications: [25],
    blacklist:       [''],
    remote:          [false],
    localOnly:       [false],
    easyApplyOnly:   [false],
  });

  ngOnInit(): void {
    // Restore form from last session if available
    if (this.state.formSnapshot) {
      this.searchForm.patchValue(this.state.formSnapshot);
      return;
    }
    // Otherwise load from saved settings
    this.settingsService.getSettings().subscribe((data) => {
      if (data.searchPreferences) {
        const p = data.searchPreferences;
        this.searchForm.patchValue({
          keywords:        p.keywords        ?? '',
          location:        p.location        ?? '',
          experienceLevel: p.experienceLevel ?? '',
          datePosted:      p.datePosted      ?? '',
          maxApplications: p.maxResults      ?? 25,
          blacklist:       p.blacklist       ?? '',
          remote:          p.remote          ?? false,
        });
      }
    });
  }

  ngOnDestroy(): void {
    // Save form values so they're restored when coming back
    this.state.formSnapshot = this.searchForm.getRawValue() as any;
  }

  search(): void {
    this.state.searchState.set('searching');
    this.state.batchState.set('idle');
    this.state.sessionExpired.set(false);
    this.state.lastSearchWasLocal.set(this.searchForm.getRawValue().localOnly ?? false);

    const v = this.searchForm.getRawValue();

    this.settingsService.saveSearchPreferences({
      keywords:        v.keywords        ?? '',
      location:        v.location        ?? '',
      experienceLevel: v.experienceLevel ?? '',
      datePosted:      v.datePosted      ?? '',
      maxResults:      v.maxApplications ?? 25,
      blacklist:       v.blacklist        ?? '',
      remote:          v.remote          ?? false,
    }).subscribe();

    this.jobService.search({
      keywords:        v.keywords ?? '',
      location:        v.location ?? '',
      experienceLevel: v.experienceLevel ?? '',
      datePosted:      v.datePosted ?? '',
      maxApplications: v.maxApplications ?? 25,
      blacklist:       v.blacklist ?? '',
      remote:          v.remote        ?? false,
      localOnly:       v.localOnly     ?? false,
      easyApplyOnly:   v.easyApplyOnly ?? false,
    }).subscribe({
      next: (res) => {
        this.state.jobs.set(res.jobs.map(j => ({ ...j, applyState: 'idle' })));
        this.state.sessionExpired.set(res.sessionExpired);
        this.state.searchState.set('done');
      },
      error: () => this.state.searchState.set('error'),
    });
  }

  applyOne(job: JobRow): void {
    this.patchJob(job.id, { applyState: 'applying' });
    this.jobService.applyOne(job.id).subscribe({
      next:  (res) => this.patchJob(job.id, { applyState: res.status, applyMessage: res.message }),
      error: ()    => this.patchJob(job.id, { applyState: 'error', applyMessage: 'API error' }),
    });
  }

  applyAllEasyApply(): void {
    const targets = this.easyApplyJobs();
    if (!targets.length) return;

    this.state.batchState.set('running');
    targets.forEach(j => this.patchJob(j.id, { applyState: 'applying' }));

    this.jobService.applyBatch(targets.map(j => j.id)).subscribe({
      next: (results) => {
        results.forEach(r => this.patchJob(r.jobId, { applyState: r.status, applyMessage: r.message }));
        this.state.batchState.set('done');
      },
      error: () => {
        targets.forEach(j => this.patchJob(j.id, { applyState: 'error' }));
        this.state.batchState.set('idle');
      },
    });
  }

  toggleDetails(job: JobRow): void {
    this.state.jobs.update(list =>
      list.map(j => j.id === job.id ? { ...j, expanded: !j.expanded } : j)
    );
  }

  hasDetails(job: JobRow): boolean {
    return !!(job.description || job.rolesAndResponsibilities ||
              job.requiredSkills || job.niceToHaveSkills || job.benefits);
  }

  copySection(key: string, text: string): void {
    navigator.clipboard.writeText(text).then(() => {
      this.copiedSection.set(key);
      setTimeout(() => this.copiedSection.set(null), 2000);
    });
  }

  openInBrowser(job: JobRow): void {
    this.patchJob(job.id, { opening: true });
    this.jobService.openInBrowser(job.url).subscribe({
      next:  () => this.patchJob(job.id, { opening: false }),
      error: () => this.patchJob(job.id, { opening: false }),
    });
  }

  private patchJob(id: string, patch: Partial<JobRow>): void {
    this.state.jobs.update(list => list.map(j => j.id === id ? { ...j, ...patch } : j));
  }
}
