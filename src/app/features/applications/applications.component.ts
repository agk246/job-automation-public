import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ApplicationService } from '../../core/services/application.service';
import { Application, ApplicationStatus, ApplicationStats } from '../../core/models/application.model';

type FilterTab = 'all' | ApplicationStatus;

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [DatePipe],
  template: `
    <div class="applications">
      <div class="page-header">
        <div>
          <h1>Applications</h1>
          <p class="subtitle">Jobs you have applied to, skipped, or that had errors.</p>
        </div>
        <button class="btn-export" (click)="exportCsv()" [disabled]="!filtered().length">
          ⬇ Export CSV
        </button>
      </div>

      <!-- ── Stats bar ──────────────────────────────────────────────────── -->
      @if (stats()) {
        <div class="stats-bar">
          <div class="stat">
            <span class="stat__value">{{ stats()!.total }}</span>
            <span class="stat__label">Total</span>
          </div>
          <div class="stat stat--optimized">
            <span class="stat__value">{{ stats()!.saved }}</span>
            <span class="stat__label">Optimized</span>
          </div>
          <div class="stat stat--applied">
            <span class="stat__value">{{ stats()!.applied }}</span>
            <span class="stat__label">Applied</span>
          </div>
          <div class="stat stat--skipped">
            <span class="stat__value">{{ stats()!.skipped }}</span>
            <span class="stat__label">Skipped</span>
          </div>
          <div class="stat stat--error">
            <span class="stat__value">{{ stats()!.errors }}</span>
            <span class="stat__label">Errors</span>
          </div>
          <div class="stat stat--today">
            <span class="stat__value">{{ stats()!.appliedToday }}</span>
            <span class="stat__label">Today</span>
          </div>
        </div>
      }

      <!-- ── Filter tabs ────────────────────────────────────────────────── -->
      <div class="tabs">
        @for (tab of tabs; track tab.value) {
          <button class="tab" [class.tab--active]="activeTab() === tab.value"
                  (click)="activeTab.set(tab.value)">
            {{ tab.label }}
            <span class="tab__count">{{ tabCount(tab.value) }}</span>
          </button>
        }
      </div>

      <!-- ── Loading skeleton ───────────────────────────────────────────── -->
      @if (loading()) {
        <div class="skeleton-list">
          @for (i of [1,2,3]; track i) {
            <div class="skeleton-card"></div>
          }
        </div>
      } @else if (error()) {
        <div class="banner banner--error">❌ Failed to load applications — make sure the API is running.</div>
      } @else if (!filtered().length) {
        <div class="empty-state">
          <div class="empty-icon">📭</div>
          <p>No {{ activeTab() === 'all' ? '' : activeTab() }} applications yet.</p>
        </div>
      } @else {
        <div class="card-list">
          @for (app of filtered(); track app.id) {
            <div class="app-card" [class.app-card--optimized]="app.status === 'optimized'"
                                  [class.app-card--applied]="app.status === 'applied'"
                                  [class.app-card--skipped]="app.status === 'skipped'"
                                  [class.app-card--error]="app.status === 'error'">

              <!-- ── Card header ────────────────────────────── -->
              <div class="card-header">
                <div class="card-info">
                  <span class="card-company">{{ app.company }}</span>
                  <span class="card-title">{{ app.title }}</span>
                  @if (app.location) {
                    <span class="card-location">📍 {{ app.location }}</span>
                  }
                </div>

                <div class="card-meta">
                  @if (app.matchScore) {
                    <span class="score-badge" [class.score-badge--high]="app.matchScore >= 75"
                                              [class.score-badge--mid]="app.matchScore >= 50 && app.matchScore < 75"
                                              [class.score-badge--low]="app.matchScore < 50">
                      ATS {{ app.matchScore }}%
                    </span>
                  }
                  <span [class]="'status-badge status-badge--' + app.status">{{ app.status }}</span>
                </div>
              </div>

              <!-- ── Card footer: dates + actions ────────────── -->
              <div class="card-footer">
                <div class="card-dates">
                  @if (app.optimizedAt) {
                    <span class="date-item">
                      <span class="date-label">Optimized</span>
                      {{ app.optimizedAt | date:'dd MMM yyyy, HH:mm' }}
                    </span>
                  }
                  @if (app.applied_at) {
                    <span class="date-item">
                      <span class="date-label">Applied</span>
                      {{ app.applied_at | date:'dd MMM yyyy' }}
                    </span>
                  }
                </div>
                <div class="card-actions">
                  @if (app.tailoredResume) {
                    <button class="btn-resume"
                            (click)="toggleResume(app.id)"
                            [class.btn-resume--open]="expandedId() === app.id">
                      📄 {{ expandedId() === app.id ? 'Hide Resume' : 'View Resume' }}
                    </button>
                  }
                  <a [href]="app.url" target="_blank" rel="noopener" class="btn-link">
                    View Job ↗
                  </a>
                  @if (app.status !== 'applied') {
                    <button class="btn-apply"
                            [disabled]="applyingId() === app.id"
                            (click)="applyNow(app)">
                      @if (applyingId() === app.id) { Marking... }
                      @else { ✓ Mark Applied }
                    </button>
                  }
                  <button class="btn-delete"
                          [disabled]="deletingId() === app.appId"
                          (click)="deleteApp(app)"
                          title="Delete this application">
                    @if (deletingId() === app.appId) { Deleting... }
                    @else { 🗑 Delete }
                  </button>
                </div>  <!-- /card-actions -->
              </div>    <!-- /card-footer -->

              <!-- ── Expandable resume panel ────────────────── -->
              @if (expandedId() === app.id && app.tailoredResume) {
                <div class="resume-panel">
                  <div class="resume-panel__header">
                    <span>Tailored Resume</span>
                    <div class="resume-panel__actions">
                      <button class="btn-copy" (click)="copyResume(app.id, app.tailoredResume!)">
                        {{ copiedId() === app.id ? '✅ Copied!' : '📋 Copy' }}
                      </button>
                      <button class="btn-download" (click)="downloadResume(app)">
                        ⬇ Download .doc
                      </button>
                    </div>
                  </div>
                  <pre class="resume-text">{{ app.tailoredResume }}</pre>
                </div>
              }

            </div>
          }
        </div>

        <p class="showing-hint">Showing {{ filtered().length }} of {{ applications().length }} records</p>
      }
    </div>
  `,
  styles: [`
    .applications { max-width: 860px; }
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1.25rem; }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #1e1e2e; }
    .subtitle { margin: 0; color: #888; font-size: 0.875rem; }

    .btn-export { padding: 0.55rem 1.1rem; background: #fff; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.85rem; font-weight: 600; cursor: pointer; color: #444; }
    .btn-export:hover:not(:disabled) { border-color: #6366f1; color: #6366f1; }
    .btn-export:disabled { opacity: 0.5; cursor: not-allowed; }

    /* Stats */
    .stats-bar { display: flex; gap: 0.75rem; margin-bottom: 1.25rem; flex-wrap: wrap; }
    .stat { background: #fff; border-radius: 10px; box-shadow: 0 1px 4px rgba(0,0,0,0.07); padding: 0.9rem 1.25rem; display: flex; flex-direction: column; align-items: center; min-width: 80px; gap: 0.2rem; }
    .stat__value { font-size: 1.5rem; font-weight: 800; color: #1e1e2e; line-height: 1; }
    .stat__label { font-size: 0.72rem; font-weight: 600; color: #aaa; text-transform: uppercase; letter-spacing: 0.05em; }
    .stat--optimized .stat__value { color: #7c3aed; }
    .stat--applied .stat__value  { color: #059669; }
    .stat--skipped .stat__value  { color: #d97706; }
    .stat--error .stat__value    { color: #dc2626; }
    .stat--today .stat__value    { color: #6366f1; }

    /* Tabs */
    .tabs { display: flex; gap: 0.25rem; margin-bottom: 1rem; border-bottom: 1px solid #e5e7eb; }
    .tab { padding: 0.55rem 1rem; border: none; background: transparent; font-size: 0.875rem; font-weight: 600; color: #888; cursor: pointer; border-bottom: 2px solid transparent; margin-bottom: -1px; display: flex; align-items: center; gap: 0.4rem; }
    .tab:hover { color: #6366f1; }
    .tab--active { color: #6366f1; border-bottom-color: #6366f1; }
    .tab__count { background: #f3f4f6; color: #666; font-size: 0.7rem; padding: 0.1rem 0.45rem; border-radius: 99px; font-weight: 700; }
    .tab--active .tab__count { background: #ede9fe; color: #6366f1; }

    /* Skeletons */
    .skeleton-list { display: flex; flex-direction: column; gap: 0.75rem; }
    .skeleton-card { height: 110px; background: linear-gradient(90deg, #f0f0f0 25%, #e8e8e8 50%, #f0f0f0 75%); background-size: 200% 100%; animation: shimmer 1.2s infinite; border-radius: 12px; }
    @keyframes shimmer { 0% { background-position: 200% 0; } 100% { background-position: -200% 0; } }

    /* Banner / empty */
    .banner { padding: 0.75rem 1rem; border-radius: 8px; font-size: 0.875rem; margin-bottom: 1rem; }
    .banner--error { background: #fef2f2; border: 1px solid #fecaca; color: #991b1b; }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: 0.5rem; padding: 4rem 2rem; color: #aaa; }
    .empty-icon { font-size: 2.5rem; }
    .empty-state p { margin: 0; font-size: 0.9rem; }

    /* Cards */
    .card-list { display: flex; flex-direction: column; gap: 0.75rem; }

    .app-card {
      background: #fff;
      border: 1px solid #e5e7eb;
      border-left: 4px solid #e5e7eb;
      border-radius: 10px;
      padding: 1rem 1.25rem;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
      transition: box-shadow 0.15s;
    }
    .app-card:hover { box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .app-card--optimized { border-left-color: #7c3aed; }
    .app-card--applied   { border-left-color: #059669; }
    .app-card--skipped   { border-left-color: #d97706; }
    .app-card--error     { border-left-color: #dc2626; }

    /* Card header */
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; gap: 1rem; }
    .card-info { display: flex; flex-direction: column; gap: 0.2rem; flex: 1; min-width: 0; }
    .card-company { font-size: 0.72rem; font-weight: 700; color: #6366f1; text-transform: uppercase; letter-spacing: 0.05em; }
    .card-title { font-size: 0.95rem; font-weight: 600; color: #1e1e2e; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
    .card-location { font-size: 0.78rem; color: #888; }

    .card-meta { display: flex; flex-direction: column; align-items: flex-end; gap: 0.35rem; flex-shrink: 0; }

    /* Score badge */
    .score-badge { font-size: 0.72rem; font-weight: 700; padding: 0.18rem 0.55rem; border-radius: 99px; }
    .score-badge--high { background: #d1fae5; color: #065f46; }
    .score-badge--mid  { background: #fef3c7; color: #92400e; }
    .score-badge--low  { background: #fee2e2; color: #991b1b; }

    /* Status badge */
    .status-badge { font-size: 0.7rem; font-weight: 700; padding: 0.18rem 0.55rem; border-radius: 99px; text-transform: uppercase; letter-spacing: 0.04em; }
    .status-badge--optimized { background: #ede9fe; color: #5b21b6; }
    .status-badge--applied   { background: #d1fae5; color: #065f46; }
    .status-badge--skipped   { background: #fef3c7; color: #92400e; }
    .status-badge--error     { background: #fee2e2; color: #991b1b; }

    /* Card footer */
    .card-footer { display: flex; justify-content: space-between; align-items: center; gap: 1rem; flex-wrap: wrap; }
    .card-dates { display: flex; flex-direction: column; gap: 0.15rem; }
    .date-item { font-size: 0.78rem; color: #888; display: flex; gap: 0.4rem; align-items: center; }
    .date-label { font-weight: 700; color: #bbb; font-size: 0.7rem; text-transform: uppercase; }

    .card-actions { display: flex; gap: 0.5rem; align-items: center; flex-wrap: wrap; }

    .btn-link { padding: 0.35rem 0.85rem; background: #f3f4f6; border: 1px solid #e5e7eb; border-radius: 6px; font-size: 0.8rem; font-weight: 600; color: #444; text-decoration: none; }
    .btn-link:hover { background: #ede9fe; border-color: #c4b5fd; color: #5b21b6; }

    .btn-apply { padding: 0.35rem 0.9rem; background: #059669; color: #fff; border: none; border-radius: 6px; font-size: 0.8rem; font-weight: 600; cursor: pointer; }
    .btn-apply:hover:not(:disabled) { background: #047857; }
    .btn-apply:disabled { opacity: 0.6; cursor: not-allowed; }

    .btn-resume { padding: 0.35rem 0.85rem; background: #ede9fe; color: #5b21b6; border: 1px solid #c4b5fd; border-radius: 6px; font-size: 0.8rem; font-weight: 600; cursor: pointer; }
    .btn-resume--open { background: #5b21b6; color: #fff; }

    .btn-delete { padding: 0.35rem 0.75rem; background: #fff; color: #dc2626; border: 1px solid #fecaca; border-radius: 6px; font-size: 0.8rem; font-weight: 600; cursor: pointer; }
    .btn-delete:hover:not(:disabled) { background: #fef2f2; border-color: #dc2626; }
    .btn-delete:disabled { opacity: 0.5; cursor: not-allowed; }

    /* Resume panel */
    .resume-panel { border-top: 1px solid #e5e7eb; padding-top: 0.75rem; }
    .resume-panel__header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.5rem; font-size: 0.78rem; font-weight: 700; color: #5b21b6; text-transform: uppercase; letter-spacing: 0.05em; }
    .resume-panel__actions { display: flex; gap: 0.4rem; }
    .btn-copy { padding: 0.25rem 0.65rem; background: #ede9fe; color: #5b21b6; border: none; border-radius: 5px; font-size: 0.75rem; font-weight: 600; cursor: pointer; }
    .btn-copy:hover { background: #c4b5fd; }
    .btn-download { padding: 0.25rem 0.65rem; background: #f0fdf4; color: #065f46; border: 1px solid #bbf7d0; border-radius: 5px; font-size: 0.75rem; font-weight: 600; cursor: pointer; }
    .btn-download:hover { background: #bbf7d0; }
    .resume-text { font-family: 'Courier New', monospace; font-size: 0.78rem; line-height: 1.6; white-space: pre-wrap; background: #f8f8fb; border: 1px solid #e5e7eb; border-radius: 6px; padding: 1rem; max-height: 400px; overflow-y: auto; margin: 0; color: #374151; }

    .showing-hint { font-size: 0.78rem; color: #bbb; margin-top: 0.75rem; text-align: right; }
  `],
})
export class ApplicationsComponent implements OnInit {
  private readonly appService = inject(ApplicationService);

  readonly applications = signal<Application[]>([]);
  readonly stats        = signal<ApplicationStats | null>(null);
  readonly loading      = signal(true);
  readonly error        = signal(false);
  readonly activeTab    = signal<FilterTab>('all');
  readonly expandedId   = signal<number | null>(null);
  readonly applyingId   = signal<number | null>(null);
  readonly copiedId     = signal<number | null>(null);
  readonly deletingId   = signal<string | null>(null);

  readonly tabs: { label: string; value: FilterTab }[] = [
    { label: 'All',       value: 'all'       },
    { label: 'Optimized', value: 'optimized' },
    { label: 'Applied',   value: 'applied'   },
    { label: 'Skipped',   value: 'skipped'   },
    { label: 'Error',     value: 'error'     },
  ];

  readonly filtered = computed(() => {
    const tab = this.activeTab();
    if (tab === 'all') return this.applications();
    return this.applications().filter(a => a.status === tab);
  });

  tabCount(tab: FilterTab): number {
    if (tab === 'all') return this.applications().length;
    return this.applications().filter(a => a.status === tab).length;
  }

  ngOnInit(): void {
    this.appService.getAll().subscribe({
      next: (apps) => { this.applications.set(apps); this.loading.set(false); },
      error: () => { this.error.set(true); this.loading.set(false); },
    });
    this.appService.getStats().subscribe({ next: (s) => this.stats.set(s) });
  }

  toggleResume(id: number): void {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  applyNow(app: Application): void {
    window.open(app.url, '_blank', 'noopener');
    this.applyingId.set(app.id);
    this.appService.markApplied(app.id).subscribe({
      next: () => {
        this.applications.update(list =>
          list.map(a => a.id === app.id
            ? { ...a, status: 'applied' as ApplicationStatus, applied_at: new Date().toISOString() }
            : a));
        this.applyingId.set(null);
        this.appService.getStats().subscribe({ next: (s) => this.stats.set(s) });
      },
      error: () => this.applyingId.set(null),
    });
  }

  deleteApp(app: Application): void {
    if (!confirm(`Delete application for "${app.title}" at ${app.company}?`)) return;
    this.deletingId.set(app.appId);
    this.appService.delete(app.appId).subscribe({
      next: () => {
        this.applications.update(list => list.filter(a => a.appId !== app.appId));
        this.deletingId.set(null);
        this.appService.getStats().subscribe({ next: (s) => this.stats.set(s) });
      },
      error: () => this.deletingId.set(null),
    });
  }

  downloadResume(app: Application): void {
    if (!app.tailoredResume) return;

    const body = this.resumeToHtml(app.tailoredResume);
    const wordDoc = `
<html xmlns:o="urn:schemas-microsoft-com:office:office"
      xmlns:w="urn:schemas-microsoft-com:office:word"
      xmlns="http://www.w3.org/TR/REC-html40">
<head>
  <meta charset="utf-8">
  <style>
    body  { font-family: Calibri, sans-serif; font-size: 11pt; margin: 2cm; color: #111; }
    h1    { font-size: 15pt; font-weight: 700; margin: 0 0 4pt; }
    h2    { font-size: 11pt; font-weight: 700; text-transform: uppercase;
            letter-spacing: 0.06em; border-bottom: 1pt solid #999;
            padding-bottom: 1pt; margin: 14pt 0 4pt; color: #1e1e2e; }
    p     { margin: 2pt 0; line-height: 1.45; }
    ul    { margin: 2pt 0 6pt 0; padding-left: 14pt; }
    li    { margin: 1pt 0; line-height: 1.45; }
    .exp  { font-weight: 700; }
    .grp strong { color: #1e1e2e; }
  </style>
</head>
<body>${body}</body>
</html>`;

    const safe = (s: string) => s.replace(/[^a-z0-9]+/gi, '-').toLowerCase();
    const blob = new Blob(['\ufeff', wordDoc], { type: 'application/msword' });
    const url  = URL.createObjectURL(blob);
    const a    = document.createElement('a');
    a.href = url;
    a.download = `${safe(app.company)}-${safe(app.title)}-resume.doc`;
    a.click();
    URL.revokeObjectURL(url);
  }

  private resumeToHtml(text: string): string {
    const lines  = text.split('\n');
    const out: string[] = [];
    let inList   = false;

    const esc = (s: string) =>
      s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

    const closeList = () => { if (inList) { out.push('</ul>'); inList = false; } };

    for (const raw of lines) {
      const line = raw.trimEnd();
      const t    = line.trim();

      if (!t) { closeList(); out.push('<p>&nbsp;</p>'); continue; }

      // ALL-CAPS section heading (≤40 chars, no bullet, no colon-only line)
      if (/^[A-Z][A-Z\s&\/\-]{1,39}$/.test(t) && !t.startsWith('•')) {
        closeList();
        out.push(`<h2>${esc(t)}</h2>`);
        continue;
      }

      // Bullet line
      if (/^[•\-\*]\s/.test(t)) {
        if (!inList) { out.push('<ul>'); inList = true; }
        out.push(`<li>${esc(t.replace(/^[•\-\*]\s*/, ''))}</li>`);
        continue;
      }

      closeList();

      // Skill-group line: "Languages: Java, C#, ..."
      const colonIdx = t.indexOf(':');
      if (colonIdx > 0 && colonIdx < 30 && /^[A-Za-z]/.test(t)) {
        const label  = esc(t.slice(0, colonIdx));
        const values = esc(t.slice(colonIdx + 1));
        out.push(`<p class="grp"><strong>${label}:</strong>${values}</p>`);
        continue;
      }

      // Experience header: "Company | Role | Dates"
      if (t.includes('|')) {
        const parts = t.split('|').map(s => esc(s.trim()));
        out.push(`<p class="exp">${parts.join(' | ')}</p>`);
        continue;
      }

      out.push(`<p>${esc(t)}</p>`);
    }

    closeList();
    return out.join('\n');
  }

  copyResume(id: number, text: string): void {
    navigator.clipboard.writeText(text).then(() => {
      this.copiedId.set(id);
      setTimeout(() => this.copiedId.set(null), 2000);
    });
  }

  exportCsv(): void {
    const rows = this.filtered();
    if (!rows.length) return;
    const headers = ['Company', 'Role', 'Location', 'Status', 'Applied At', 'ATS Score', 'URL'];
    const lines = rows.map(a =>
      [a.company, a.title, a.location ?? '', a.status, a.applied_at ?? '', a.matchScore ?? '', a.url]
        .map(v => `"${String(v).replace(/"/g, '""')}"`)
        .join(','));
    const csv  = [headers.join(','), ...lines].join('\n');
    const blob = new Blob([csv], { type: 'text/csv' });
    const url  = URL.createObjectURL(blob);
    const a    = document.createElement('a');
    a.href = url; a.download = 'applications.csv'; a.click();
    URL.revokeObjectURL(url);
  }
}
