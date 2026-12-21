import { Component, inject, signal, computed, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { ResumeService } from '../../core/services/resume.service';
import { OptimizeResumeResult, ResumeVersionSummary, JobPickerItem, GapAssessmentItem, SkillCoverageItem, ClassifiedSkill, SkillCategory, MultiRoleOptimizeResult, RoleVariantResult } from '../../core/models/resume.model';

type PageState  = 'idle' | 'optimizing' | 'done' | 'error';
type InputMode  = 'job' | 'paste';   // job = pick from DB, paste = manual text

@Component({
  selector: 'app-resume',
  standalone: true,
  imports: [FormsModule, DatePipe],
  template: `
    <div class="resume-page">
      <div class="page-header">
        <div>
          <h1>Resume Optimizer</h1>
          <p class="subtitle">
            Tailors your resume using the job's title, responsibilities, required skills,
            and nice-to-have skills — not just the description.
          </p>
        </div>
      </div>

      <!-- ── Top row: Resume + Job source ─────────────────────────────── -->
      <div class="top-grid">

        <!-- Resume input -->
        <div class="input-card">
          <div class="input-card__header">
            <span class="input-card__title">Your Resume</span>
            <div class="header-actions">
              <div class="view-toggle">
                <button class="view-btn" [class.view-btn--active]="resumeView() === 'edit'"
                        (click)="resumeView.set('edit')">Edit</button>
                <button class="view-btn" [class.view-btn--active]="resumeView() === 'preview'"
                        (click)="resumeView.set('preview')"
                        [disabled]="!resumeText().trim()">Preview</button>
              </div>

              <!-- File upload button -->
              <label class="upload-btn" title="Upload resume (.txt, .docx, .doc, .pdf)">
                <svg class="upload-icon" viewBox="0 0 20 20" fill="currentColor">
                  <path fill-rule="evenodd" d="M8 4a3 3 0 00-3 3v4a5 5 0 0010 0V7a1 1 0 112 0v4a7 7 0 11-14 0V7a5 5 0 0110 0v4a3 3 0 11-6 0V7a1 1 0 012 0v4a1 1 0 102 0V7a3 3 0 00-3-3z" clip-rule="evenodd"/>
                </svg>
                Upload
                <input #fileInput type="file" accept=".txt,.doc,.docx,.pdf"
                       style="display:none"
                       (change)="uploadResume($event)">
              </label>

              <span class="char-count">
                @if (uploadFileName()) { 📄 {{ uploadFileName() }} · }
                {{ resumeText().length }} chars
              </span>
            </div>
          </div>

          <!-- Upload error / status -->
          @if (uploadError()) {
            <div class="upload-error">⚠ {{ uploadError() }}</div>
          }
          @if (uploadParsing()) {
            <div class="upload-parsing">⏳ Reading file...</div>
          }

          @if (resumeView() === 'edit') {
            <textarea class="textarea"
              placeholder="Paste your resume here, or upload a .txt or .docx file using the button above."
              [value]="resumeText()"
              (input)="resumeText.set($any($event.target).value)"
              rows="20">
            </textarea>
          } @else {
            <div class="doc-preview" [innerHTML]="resumeHtml()"></div>
          }
        </div>

        <!-- Job source -->
        <div class="job-source">

          <!-- Mode toggle -->
          <div class="mode-toggle">
            <button class="mode-btn" [class.mode-btn--active]="inputMode() === 'job'"
                    (click)="inputMode.set('job')">
              Pick a Searched Job
            </button>
            <button class="mode-btn" [class.mode-btn--active]="inputMode() === 'paste'"
                    (click)="inputMode.set('paste')">
              Paste Job Text
            </button>
          </div>

          <!-- Mode: pick from DB ─────────────────────────────────────── -->
          @if (inputMode() === 'job') {
            <div class="input-card" style="flex:1">
              <div class="input-card__header">
                <span class="input-card__title">Select Job</span>
                <span class="char-count">{{ jobs().length }} jobs</span>
              </div>

              <div class="job-search-row">
                <input class="job-search-input"
                       placeholder="Filter by title or company..."
                       [value]="jobSearchQuery()"
                       (input)="onJobSearch($any($event.target).value)" />
              </div>

              @if (jobs().length === 0) {
                <div class="empty-jobs">
                  @if (jobSearchQuery()) {
                    No jobs match "{{ jobSearchQuery() }}" — try a different keyword.
                  } @else {
                    No jobs yet — run a job search first, or check your skill profile settings.
                  }
                </div>
              } @else {
                <div class="job-list">
                  @for (j of jobs(); track j.id) {
                    <div class="job-item"
                         [class.job-item--selected]="selectedJobId() === j.id"
                         (click)="selectJob(j)">
                      <div class="job-item__main">
                        <span class="job-item__title">{{ j.title }}</span>
                        <span class="job-item__company">{{ j.company }}</span>
                        <span class="job-item__meta">
                          @if (j.postedDate) { <span title="Posted">📅 {{ j.postedDate }}</span> }
                          @if (j.createdAt)  { <span title="Saved to DB">💾 {{ j.createdAt }}</span> }
                          @if (j.lastAppliedAt) { <span title="Last activity">🕐 {{ j.lastAppliedAt }}</span> }
                          @if (j.applicationStatus) {
                            <span class="job-item__status job-item__status--{{ j.applicationStatus!.toLowerCase() }}">{{ j.applicationStatus }}</span>
                          }
                        </span>
                      </div>
                      <div class="job-item__badges">
                        @if (j.tailoredResume) {
                          <span class="details-badge details-badge--resume" title="Has tailored resume — will auto-fill">📄 Resume</span>
                        }
                        @if (j.hasDetails) {
                          <span class="details-badge">Full Details</span>
                        } @else {
                          <span class="details-badge details-badge--bare">Basic</span>
                        }
                      </div>
                    </div>
                  }
                </div>
              }
            </div>
          }

          <!-- Mode: paste ──────────────────────────────────────────────── -->
          @if (inputMode() === 'paste') {
            <div class="input-card" style="flex:1">
              <div class="input-card__header">
                <span class="input-card__title">Job Description</span>
                <span class="char-count">{{ rawJobText().length }} chars</span>
              </div>
              <textarea class="textarea"
                placeholder="Paste the full job description, requirements, responsibilities..."
                [value]="rawJobText()"
                (input)="rawJobText.set($any($event.target).value)"
                rows="20">
              </textarea>
            </div>
          }

        </div>
      </div>

      <!-- ── Action bar ──────────────────────────────────────────────── -->
      <div class="action-bar">
        <button class="btn-optimize"
                [disabled]="!canOptimize() || pageState() === 'optimizing'"
                (click)="optimize()">
          @if (pageState() === 'optimizing') {
            <span class="spinner"></span> Analyzing &amp; Optimizing...
          } @else {
            ✨ Optimize Resume
          }
        </button>

        <button class="btn-multirole"
                [disabled]="resumeText().trim().length < 50 || multiRoleState() === 'loading'"
                (click)="generateMultiRole()"
                title="Generate 3 role-specific versions in parallel">
          @if (multiRoleState() === 'loading') {
            <span class="spinner spinner--dark"></span> Generating Roles...
          } @else {
            🎯 Multi-Role Versions
          }
        </button>

        @if (!canOptimize() && resumeText().length > 0) {
          <span class="hint-msg">
            {{ inputMode() === 'job' ? 'Select a job from the list above.' : 'Paste a job description above.' }}
          </span>
        }
        @if (pageState() === 'error') {
          <span class="error-msg">❌ Optimization failed — check the API and OpenAI key.</span>
        }
        @if (multiRoleState() === 'error') {
          <span class="error-msg">❌ Multi-role generation failed.</span>
        }
      </div>

      <!-- ── Multi-Role Results ─────────────────────────────────────── -->
      @if (multiRoleResult()) {
        <div class="multirole-section">
          <div class="multirole-header">
            <h2 class="multirole-title">🎯 Multi-Role Strategy</h2>
            <p class="multirole-subtitle">
              Your resume tailored for <strong>{{ sortedVariants().length }}</strong> roles in parallel.
              Best match: <strong>{{ multiRoleResult()!.bestRole }}</strong>
              at <strong>{{ multiRoleResult()!.bestScore }}%</strong> ATS score.
            </p>
          </div>

          <div class="role-cards">
            @for (v of sortedVariants(); track v.roleName) {
              <div class="role-card" [class.role-card--best]="v.roleName === multiRoleResult()!.bestRole">
                @if (v.roleName === multiRoleResult()!.bestRole) {
                  <span class="best-badge">Best Match</span>
                }
                <div class="role-card__header">
                  <span class="role-name">{{ v.displayName }}</span>
                  <div class="role-scores">
                    <span class="role-score-ats" [class.score-high]="v.atsScore >= 80"
                          [class.score-mid]="v.atsScore >= 60 && v.atsScore < 80"
                          [class.score-low]="v.atsScore < 60">
                      ATS {{ v.atsScore }}%
                    </span>
                    <span class="role-score-fit">Fit {{ v.confidence }}%</span>
                  </div>
                </div>

                @if (v.keyStrengths.length > 0) {
                  <div class="role-strengths">
                    @for (s of v.keyStrengths; track s) {
                      <span class="strength-chip">{{ s }}</span>
                    }
                  </div>
                }

                <div class="role-card__actions">
                  <button class="role-btn role-btn--view"
                          (click)="toggleRoleExpand(v.roleName)">
                    {{ expandedRoleName() === v.roleName ? 'Hide' : 'View' }} Resume
                  </button>
                  <button class="role-btn role-btn--doc"
                          (click)="downloadRoleDoc(v)">
                    📥 .doc
                  </button>
                  <button class="role-btn role-btn--txt"
                          (click)="downloadRoleTxt(v)">
                    📥 .txt
                  </button>
                </div>

                @if (expandedRoleName() === v.roleName) {
                  <div class="role-resume-preview"
                       [innerHTML]="formatRoleHtml(v.tailoredResume)">
                  </div>
                }
              </div>
            }
          </div>
        </div>
      }

      <!-- ── Critical Gap Alert ────────────────────────────────────── -->
      @if (criticalGaps().length > 0) {
        <div class="critical-alert">
          <div class="critical-alert__icon">⚠️</div>
          <div class="critical-alert__body">
            <strong>Critical Gap Alert — Read Before Applying</strong>
            <p>
              Your resume is missing {{ criticalGaps().length }} hard-required skill(s):
              <strong>{{ criticalGaps().slice(0, 3).map(g => g.requirement).join(', ') }}{{ criticalGaps().length > 3 ? ' ...' : '' }}</strong>.
              These are flagged as <em>Critical</em> because they are required by the job but absent from your resume.
              Address them before applying or your resume will likely be filtered by ATS.
            </p>
          </div>
        </div>
      }

      <!-- ── Results ────────────────────────────────────────────────── -->
      @if (result()) {
        <div class="results">

          <!-- Score ring bar -->
          <div class="score-bar">
            <div class="score-card">
              <span class="score-label">Before</span>
              <div class="score-ring">
                <svg viewBox="0 0 36 36">
                  <path class="ring-bg" d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"/>
                  <path class="ring-fill ring-fill--before"
                        [attr.stroke-dasharray]="result()!.matchScoreBefore + ', 100'"
                        d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"/>
                </svg>
                <span class="score-number">{{ result()!.matchScoreBefore }}%</span>
              </div>
            </div>

            <div class="score-arrow">→</div>

            <div class="score-card">
              <span class="score-label">After</span>
              <div class="score-ring">
                <svg viewBox="0 0 36 36">
                  <path class="ring-bg" d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"/>
                  <path class="ring-fill ring-fill--after"
                        [attr.stroke-dasharray]="result()!.matchScoreAfter + ', 100'"
                        d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"/>
                </svg>
                <span class="score-number">{{ result()!.matchScoreAfter }}%</span>
              </div>
            </div>

            <div class="score-delta" [class.delta--up]="scoreDelta() > 0">
              @if (scoreDelta() > 0) { +{{ scoreDelta() }}% improvement }
              @else if (scoreDelta() === 0) { No change }
              @else { {{ scoreDelta() }}% }
            </div>
          </div>

          <!-- Self-Training Impact panel -->
          @if (result()!.training && hasTrainingActivity()) {
            <div class="training-card">
              <div class="training-card__header">
                <span class="training-card__title">Self-Training — What Was Learned</span>
                <span class="training-card__badge">Active</span>
              </div>
              <div class="training-rows">
                @if (result()!.training!.newSkillsFromJd.length > 0) {
                  <div class="training-row">
                    <span class="training-row__label training-row__label--new">New from JD</span>
                    <div class="training-chips">
                      @for (s of result()!.training!.newSkillsFromJd; track s) {
                        <span class="training-chip training-chip--new">{{ s }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.training!.newSkillsFromResume.length > 0) {
                  <div class="training-row">
                    <span class="training-row__label training-row__label--resume">New from Resume</span>
                    <div class="training-chips">
                      @for (s of result()!.training!.newSkillsFromResume; track s) {
                        <span class="training-chip training-chip--resume">{{ s }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.training!.memoryInjectedSkills.length > 0) {
                  <div class="training-row">
                    <span class="training-row__label training-row__label--memory">Memory-Injected</span>
                    <div class="training-chips">
                      @for (s of result()!.training!.memoryInjectedSkills; track s) {
                        <span class="training-chip training-chip--memory">{{ s }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.training!.aiVerifiedSkills.length > 0) {
                  <div class="training-row">
                    <span class="training-row__label training-row__label--ai">AI-Verified</span>
                    <div class="training-chips">
                      @for (s of result()!.training!.aiVerifiedSkills.slice(0, 10); track s) {
                        <span class="training-chip training-chip--ai">{{ s }}</span>
                      }
                      @if (result()!.training!.aiVerifiedSkills.length > 10) {
                        <span class="training-chip training-chip--more">+{{ result()!.training!.aiVerifiedSkills.length - 10 }} more</span>
                      }
                    </div>
                  </div>
                }
              </div>
            </div>
          }

          <!-- Classified Skills by Category -->
          @if (classifiedByCategory()) {
            <div class="classified-card">
              <h3 class="classified-title">Job Required Skills by Category</h3>
              <div class="classified-grid">
                @for (group of classifiedByCategory()!; track group.category) {
                  <div class="cat-group">
                    <span class="cat-label cat-label--{{ group.category.toLowerCase() }}">
                      {{ group.category }}
                    </span>
                    <div class="cat-chips">
                      @for (skill of group.skills; track skill) {
                        <span class="cat-chip">{{ skill }}</span>
                      }
                    </div>
                  </div>
                }
              </div>
            </div>
          }

          <!-- Skill Coverage Analysis -->
          @if (coverageStats()) {
            <div class="coverage-card">
              <div class="coverage-header">
                <h3 class="coverage-title">Skill Coverage Analysis</h3>
                <div class="coverage-summary">
                  <span class="cov-stat cov-stat--direct">{{ coverageStats()!.direct.length }} Direct</span>
                  <span class="cov-stat cov-stat--partial">{{ coverageStats()!.partial.length }} Partial</span>
                  <span class="cov-stat cov-stat--gap">{{ coverageStats()!.gap.length }} Gap{{ coverageStats()!.gap.length !== 1 ? 's' : '' }}</span>
                </div>
              </div>
              <div class="coverage-grid">

                @if (coverageStats()!.direct.length > 0) {
                  <div class="cov-section cov-section--direct">
                    <div class="cov-section__label">✓ Direct Match</div>
                    @for (item of coverageStats()!.direct; track item.skill) {
                      <div class="cov-item">
                        <span class="cov-skill">{{ item.skill }}</span>
                        @if (item.matchType === 'semantic') {
                          <span class="cov-badge cov-badge--semantic" title="Matched by semantic similarity (embedding cosine score)">semantic</span>
                        }
                        @if (item.evidence) {
                          <span class="cov-evidence">{{ item.evidence }}</span>
                        }
                      </div>
                    }
                  </div>
                }

                @if (coverageStats()!.partial.length > 0) {
                  <div class="cov-section cov-section--partial">
                    <div class="cov-section__label">⚡ Partial Match</div>
                    @for (item of coverageStats()!.partial; track item.skill) {
                      <div class="cov-item">
                        <span class="cov-skill">{{ item.skill }}</span>
                        @if (item.matchType === 'semantic') {
                          <span class="cov-badge cov-badge--semantic" title="Matched by semantic similarity (embedding cosine score)">semantic</span>
                        }
                        @if (item.evidence) {
                          <span class="cov-evidence">{{ item.evidence }}</span>
                        }
                      </div>
                    }
                  </div>
                }

                @if (coverageStats()!.gap.length > 0) {
                  <div class="cov-section cov-section--gap">
                    <div class="cov-section__label">✗ Gaps</div>
                    @for (item of coverageStats()!.gap; track item.skill) {
                      <div class="cov-item">
                        <span class="cov-skill">{{ item.skill }}</span>
                      </div>
                    }
                  </div>
                }

              </div>
            </div>
          }

          <!-- Job Insights panel -->
          @if (result()!.jobInsights) {
            <div class="insights-card">
              <h3 class="insights__title">Job Requirements Extracted</h3>
              <div class="insights-grid">
                @if (result()!.jobInsights!.techSkills.length > 0) {
                  <div class="insights-section">
                    <span class="insights-section__label">Required Tech Skills</span>
                    <div class="chips">
                      @for (s of result()!.jobInsights!.techSkills; track s) {
                        <span class="chip chip--tech">{{ s }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.jobInsights!.softSkills.length > 0) {
                  <div class="insights-section">
                    <span class="insights-section__label">Soft Skills</span>
                    <div class="chips">
                      @for (s of result()!.jobInsights!.softSkills; track s) {
                        <span class="chip chip--soft">{{ s }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.jobInsights!.experienceSignals.length > 0) {
                  <div class="insights-section">
                    <span class="insights-section__label">Experience Requirements</span>
                    <div class="chips">
                      @for (e of result()!.jobInsights!.experienceSignals; track e) {
                        <span class="chip chip--exp">{{ e }}</span>
                      }
                    </div>
                  </div>
                }
                @if (result()!.jobInsights!.keyResponsibilities.length > 0) {
                  <div class="insights-section insights-section--full">
                    <span class="insights-section__label">Key Responsibilities</span>
                    <ul class="insights-list">
                      @for (r of result()!.jobInsights!.keyResponsibilities.slice(0, 5); track r) {
                        <li>{{ r }}</li>
                      }
                    </ul>
                  </div>
                }
              </div>
            </div>
          }

          <!-- Suggestions strip (critical only) -->
          @if (result()!.suggestions.length > 0) {
            <div class="suggestions-strip">
              <span class="suggestions-strip__label">💡 Notes</span>
              <ul class="suggestions-strip__list">
                @for (s of result()!.suggestions.slice(0, 4); track s) {
                  <li [class.suggestions-strip__item--critical]="s.startsWith('CRITICAL')">{{ s }}</li>
                }
              </ul>
            </div>
          }

          <!-- Honest Assessment table -->
          @if (sortedGapAssessment().length > 0) {
            <div class="gap-card">
              <h3 class="gap-card__title">Honest Assessment</h3>
              <p class="gap-card__subtitle">Per-requirement gap analysis — sorted by severity</p>
              <div class="gap-table-wrap">
                <table class="gap-table">
                  <thead>
                    <tr>
                      <th>Job Requirement</th>
                      <th>Your Profile</th>
                      <th>Gap Level</th>
                    </tr>
                  </thead>
                  <tbody>
                    @for (item of sortedGapAssessment(); track item.requirement) {
                      <tr>
                        <td class="gap-req">{{ item.requirement }}</td>
                        <td class="gap-profile">
                          @if (item.yourProfile.startsWith('Related:')) {
                            <span class="gap-related-prefix">Related:</span>
                            {{ item.yourProfile.slice(8) }}
                          } @else {
                            {{ item.yourProfile }}
                          }
                        </td>
                        <td><span class="gap-badge gap-badge--{{ item.gapLevel.toLowerCase() }}">{{ item.gapLevel }}</span></td>
                      </tr>
                    }
                  </tbody>
                </table>
              </div>
              <div class="gap-legend">
                <span class="gap-badge gap-badge--strong">Strong</span> Found in resume &nbsp;·&nbsp;
                <span class="gap-badge gap-badge--moderate">Moderate</span> Related experience &nbsp;·&nbsp;
                <span class="gap-badge gap-badge--critical">Critical</span> Hard requirement missing &nbsp;·&nbsp;
                <span class="gap-badge gap-badge--weak">Weak</span> Nice-to-have missing
              </div>
            </div>
          }

          <!-- Compare toolbar -->
          <div class="compare-toolbar">
            <span class="compare-toolbar__label">Compare View</span>
            <div class="view-toggle">
              <button class="view-btn" [class.view-btn--active]="compareMode() === 'side'"
                      (click)="compareMode.set('side')">⬛ Side by Side</button>
              <button class="view-btn" [class.view-btn--active]="compareMode() === 'diff'"
                      (click)="compareMode.set('diff')">🔀 Diff</button>
              <button class="view-btn" [class.view-btn--active]="compareMode() === 'tailored'"
                      (click)="compareMode.set('tailored')">✨ Tailored Only</button>
            </div>
            <div class="compare-actions">
              <button class="btn-copy btn-copy--primary" (click)="copy(result()!.tailoredResume, 'tail')">
                {{ copiedKey() === 'tail' ? '✅ Copied!' : '📋 Copy Tailored' }}
              </button>
              <button class="btn-download btn-download--doc" (click)="downloadDoc(result()!.tailoredResume)">⬇ Download .doc</button>
              <button class="btn-download" (click)="downloadTxt(result()!.tailoredResume)">⬇ .txt</button>
            </div>
          </div>

          <!-- Side by side -->
          @if (compareMode() === 'side') {
            <div class="compare-grid">
              <div class="compare-card">
                <div class="compare-card__header">
                  <span class="compare-card__title">Original Resume</span>
                  <button class="btn-copy" (click)="copy(resumeText(), 'orig')">
                    {{ copiedKey() === 'orig' ? '✅ Copied!' : 'Copy' }}
                  </button>
                </div>
                <div class="doc-preview doc-preview--result" [innerHTML]="resumeHtml()"></div>
              </div>
              <div class="compare-card compare-card--tailored">
                <div class="compare-card__header">
                  <span class="compare-card__title">✨ Tailored Resume</span>
                  <div class="hl-legend">
                    <span class="hl-legend__dot hl-legend__dot--add"></span><span>Added</span>
                    <span class="hl-legend__dot hl-legend__dot--change"></span><span>Changed</span>
                    <span class="hl-legend__dot hl-legend__dot--word"></span><span>New words</span>
                  </div>
                </div>
                <div class="doc-preview doc-preview--result" [innerHTML]="tailoredHtmlHighlighted()"></div>
              </div>
            </div>
          }

          <!-- Diff view -->
          @if (compareMode() === 'diff') {
            <div class="compare-card compare-card--full">
              <div class="compare-card__header">
                <span class="compare-card__title">🔀 Changes — Original vs Tailored</span>
                <div class="diff-legend">
                  <span class="diff-legend__item diff-legend__item--add">+ Added</span>
                  <span class="diff-legend__item diff-legend__item--remove">− Removed</span>
                </div>
              </div>
              <div class="diff-view" [innerHTML]="diffHtml()"></div>
            </div>
          }

          <!-- Tailored only -->
          @if (compareMode() === 'tailored') {
            <div class="compare-card compare-card--full compare-card--tailored">
              <div class="compare-card__header">
                <span class="compare-card__title">✨ Tailored Resume — Document View</span>
              </div>
              <div class="doc-preview doc-preview--full" [innerHTML]="tailoredHtml()"></div>
            </div>
          }
        </div>
      }

      <!-- ── Version history (hidden for now) ───────────────────────────
      @if (versions().length > 0) {
        <div class="history">
          <h2 class="history__title">Previous Versions</h2>
          <div class="history-list">
            @for (v of versions(); track v.id) {
              <div class="history-item">
                <div class="history-item__info">
                  <span class="history-item__role">{{ v.jobTitle || 'Untitled' }}</span>
                  <span class="history-item__company">{{ v.company }}</span>
                  <span class="history-item__date">{{ v.createdAt | date:'MMM d, y · h:mm a' }}</span>
                </div>
                <div class="history-item__scores">
                  <span class="score-pill score-pill--before">{{ v.matchScoreBefore }}%</span>
                  <span>→</span>
                  <span class="score-pill score-pill--after">{{ v.matchScoreAfter }}%</span>
                </div>
              </div>
            }
          </div>
        </div>
      }
      ── -->

    </div>
  `,
  styles: [`
    .resume-page { max-width: 1200px; }
    .page-header { margin-bottom: 1.5rem; }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #1e1e2e; }
    .subtitle { margin: 0; color: #888; font-size: 0.875rem; }

    /* ── Top grid ── */
    .top-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; margin-bottom: 1rem; }
    .job-source { display: flex; flex-direction: column; gap: 0.75rem; }

    /* ── Mode toggle ── */
    .mode-toggle { display: flex; background: #f3f4f6; border-radius: 8px; padding: 3px; gap: 3px; }
    .mode-btn { flex: 1; padding: 0.45rem 0.5rem; border: none; background: transparent; border-radius: 6px; font-size: 0.8rem; font-weight: 600; color: #666; cursor: pointer; transition: all 0.15s; }
    .mode-btn--active { background: #fff; color: #6366f1; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }

    /* ── Input cards ── */
    .input-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); overflow: hidden; display: flex; flex-direction: column; }
    .input-card__header { display: flex; justify-content: space-between; align-items: center; padding: 0.65rem 1rem; border-bottom: 1px solid #f0f0f5; background: #f8f8fb; flex-shrink: 0; }
    .input-card__title { font-size: 0.78rem; font-weight: 700; color: #444; text-transform: uppercase; letter-spacing: 0.05em; }
    .char-count { font-size: 0.72rem; color: #bbb; }
    .textarea { flex: 1; border: none; outline: none; resize: none; padding: 1rem; font-size: 0.82rem; line-height: 1.6; color: #333; font-family: 'Consolas','Monaco',monospace; background: #fff; }
    .textarea::placeholder { color: #ccc; }

    /* ── Job list ── */
    .empty-jobs { padding: 2rem 1rem; text-align: center; color: #bbb; font-size: 0.85rem; }
    .job-item__badges { display: flex; gap: 0.3rem; align-items: center; flex-shrink: 0; }
    .details-badge--resume { background: #ede9fe; color: #5b21b6; }
    .job-search-row { padding: 0.5rem 0.75rem 0; }
    .job-search-input { width: 100%; padding: 0.45rem 0.75rem; border: 1px solid #e5e7eb; border-radius: 6px; font-size: 0.83rem; background: #fafafa; box-sizing: border-box; }
    .job-search-input:focus { outline: none; border-color: #6366f1; background: #fff; }
    .job-list { overflow-y: auto; max-height: 520px; display: flex; flex-direction: column; }
    .job-item { display: flex; align-items: center; justify-content: space-between; padding: 0.7rem 1rem; cursor: pointer; border-bottom: 1px solid #f3f4f6; transition: background 0.12s; }
    .job-item:hover { background: #f8f8fb; }
    .job-item--selected { background: #ede9fe !important; }
    .job-item__main { display: flex; flex-direction: column; gap: 0.1rem; flex: 1; min-width: 0; }
    .job-item__title { font-size: 0.85rem; font-weight: 600; color: #1e1e2e; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
    .job-item__company { font-size: 0.72rem; color: #888; }
    .job-item__meta { display: flex; flex-wrap: wrap; gap: 0.4rem; align-items: center; margin-top: 0.2rem; }
    .job-item__meta span { font-size: 0.68rem; color: #9ca3af; }
    .job-item__status { padding: 0.1rem 0.45rem; border-radius: 4px; font-size: 0.65rem; font-weight: 600; text-transform: uppercase; letter-spacing: 0.03em; }
    .job-item__status--saved     { background: #f0fdf4; color: #16a34a; }
    .job-item__status--applied   { background: #eff6ff; color: #2563eb; }
    .job-item__status--skipped   { background: #f9fafb; color: #6b7280; }
    .job-item__status--interview { background: #fef9c3; color: #ca8a04; }
    .job-item__status--offered   { background: #ecfdf5; color: #059669; }
    .job-item__status--rejected  { background: #fef2f2; color: #dc2626; }
    .details-badge { font-size: 0.65rem; font-weight: 700; padding: 0.15rem 0.45rem; border-radius: 99px; white-space: nowrap; background: #d1fae5; color: #065f46; margin-left: 0.5rem; }
    .details-badge--bare { background: #f3f4f6; color: #999; }

    /* ── Action bar ── */
    .action-bar { display: flex; align-items: center; gap: 1rem; margin-bottom: 1.5rem; }
    .btn-optimize { padding: 0.75rem 2rem; background: linear-gradient(135deg, #6366f1, #8b5cf6); color: #fff; border: none; border-radius: 8px; font-size: 0.95rem; font-weight: 700; cursor: pointer; display: flex; align-items: center; gap: 0.5rem; box-shadow: 0 2px 8px rgba(99,102,241,0.35); transition: opacity 0.15s; }
    .btn-optimize:hover:not(:disabled) { opacity: 0.9; }
    .btn-optimize:disabled { opacity: 0.5; cursor: not-allowed; }
    .hint-msg { font-size: 0.82rem; color: #aaa; }
    .error-msg { font-size: 0.875rem; color: #dc2626; }

    /* ── Score bar ── */
    .results { display: flex; flex-direction: column; gap: 1.25rem; }
    .score-bar { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem 2rem; display: flex; align-items: center; gap: 2rem; }
    .score-card { display: flex; flex-direction: column; align-items: center; gap: 0.5rem; }
    .score-label { font-size: 0.72rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.05em; }
    .score-ring { position: relative; width: 80px; height: 80px; }
    .score-ring svg { transform: rotate(-90deg); }
    .ring-bg { fill: none; stroke: #f0f0f5; stroke-width: 3.5; }
    .ring-fill { fill: none; stroke-width: 3.5; stroke-linecap: round; }
    .ring-fill--before { stroke: #f59e0b; }
    .ring-fill--after  { stroke: #10b981; }
    .score-number { position: absolute; inset: 0; display: flex; align-items: center; justify-content: center; font-size: 1.1rem; font-weight: 800; color: #1e1e2e; }
    .score-arrow { font-size: 1.5rem; color: #ccc; }
    .score-delta { font-size: 1rem; font-weight: 700; color: #888; }
    .delta--up { color: #10b981; }

    /* ── Suggestions strip ── */
    .suggestions-strip { background: #f8f8fb; border-radius: 10px; border: 1px solid #e8e8f0; padding: 0.875rem 1.25rem; display: flex; gap: 1rem; align-items: flex-start; }
    .suggestions-strip__label { font-size: 0.72rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.06em; white-space: nowrap; padding-top: 0.1rem; }
    .suggestions-strip__list { margin: 0; padding: 0; list-style: none; display: flex; flex-direction: column; gap: 0.3rem; }
    .suggestions-strip__list li { font-size: 0.8rem; color: #555; line-height: 1.5; }
    .suggestions-strip__item--critical { color: #9a3412; font-weight: 600; }

    /* ── Compare grid ── */
    .compare-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .compare-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); overflow: hidden; display: flex; flex-direction: column; max-height: 520px; }
    .compare-card--tailored { border: 2px solid #6366f1; }
    .compare-card__header { display: flex; justify-content: space-between; align-items: center; padding: 0.65rem 1rem; background: #f8f8fb; border-bottom: 1px solid #f0f0f5; flex-shrink: 0; }
    .compare-card__title { font-size: 0.78rem; font-weight: 700; color: #444; text-transform: uppercase; letter-spacing: 0.04em; }
    .btn-copy { padding: 0.25rem 0.75rem; background: #f3f4f6; border: 1px solid #e5e7eb; border-radius: 5px; font-size: 0.75rem; cursor: pointer; color: #555; }
    .btn-copy:hover { border-color: #6366f1; color: #6366f1; }
    .btn-copy--primary { background: #ede9fe; border-color: #6366f1; color: #4f46e5; font-weight: 600; }
    .resume-text { margin: 0; padding: 1rem; font-size: 0.78rem; line-height: 1.65; color: #333; font-family: 'Consolas','Monaco',monospace; white-space: pre-wrap; word-break: break-word; overflow-y: auto; flex: 1; }

    .score-pill { padding: 0.2rem 0.6rem; border-radius: 99px; font-size: 0.72rem; font-weight: 700; }
    .score-pill--before { background: #fef3c7; color: #92400e; }
    .score-pill--after  { background: #d1fae5; color: #065f46; }

    .spinner { display: inline-block; width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.35); border-top-color: #fff; border-radius: 50%; animation: spin 0.7s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }

    /* ── View toggle ── */
    .header-actions { display: flex; align-items: center; gap: 0.5rem; }
    .view-toggle { display: flex; background: #f0f0f5; border-radius: 6px; padding: 2px; gap: 2px; }
    .view-toggle--sm .view-btn { padding: 0.2rem 0.5rem; font-size: 0.7rem; }
    .view-btn { padding: 0.25rem 0.65rem; border: none; background: transparent; border-radius: 4px; font-size: 0.72rem; font-weight: 600; color: #888; cursor: pointer; transition: all 0.12s; }
    .view-btn--active { background: #fff; color: #6366f1; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
    .view-btn:disabled { opacity: 0.4; cursor: not-allowed; }

    /* ── Download btn ── */
    .btn-download { padding: 0.25rem 0.65rem; background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 5px; font-size: 0.72rem; font-weight: 600; color: #065f46; cursor: pointer; white-space: nowrap; }
    .btn-download:hover { background: #dcfce7; }
    .btn-download--doc { background: #eff6ff; border-color: #bfdbfe; color: #1d4ed8; }
    .btn-download--doc:hover { background: #dbeafe; }

    /* ── Document preview ── */
    .doc-preview {
      flex: 1;
      overflow-y: auto;
      padding: 1.5rem 2rem;
      background: #fff;
      font-family: 'Georgia', 'Times New Roman', serif;
      font-size: 0.82rem;
      line-height: 1.7;
      color: #1a1a2e;
    }
    .doc-preview--result { max-height: 520px; }

    :host ::ng-deep .doc-preview .resume-name {
      font-size: 1.4rem; font-weight: 700; text-align: center;
      color: #1e1e2e; margin: 0 0 0.15rem; font-family: 'Arial', sans-serif;
      letter-spacing: 0.05em; text-transform: uppercase;
    }
    :host ::ng-deep .doc-preview .resume-contact {
      text-align: center; font-size: 0.75rem; color: #666;
      margin-bottom: 1rem; font-family: 'Arial', sans-serif;
    }
    :host ::ng-deep .doc-preview .section-heading {
      font-size: 0.78rem; font-weight: 700; letter-spacing: 0.12em;
      text-transform: uppercase; color: #1e1e2e;
      border-bottom: 1.5px solid #1e1e2e; margin: 1rem 0 0.4rem;
      padding-bottom: 0.15rem; font-family: 'Arial', sans-serif;
    }
    :host ::ng-deep .doc-preview .resume-bullet {
      display: flex; gap: 0.5rem; margin: 0.15rem 0; padding-left: 0.5rem;
    }
    :host ::ng-deep .doc-preview .resume-bullet::before {
      content: '•'; color: #6366f1; flex-shrink: 0; font-weight: 700;
    }
    :host ::ng-deep .doc-preview .resume-para { margin: 0.2rem 0; }
    :host ::ng-deep .doc-preview .job-title {
      font-weight: 700; font-size: 0.82rem; color: #1e1e2e;
      font-family: 'Arial', sans-serif; margin-top: 0.5rem;
    }
    :host ::ng-deep .doc-preview .job-meta {
      font-size: 0.75rem; color: #666; font-style: italic; margin-bottom: 0.2rem;
    }
    :host ::ng-deep .doc-preview hr.section-divider {
      border: none; border-top: 1px solid #e5e7eb; margin: 0.75rem 0;
    }

    /* ── Compare toolbar ── */
    .compare-toolbar {
      display: flex; align-items: center; gap: 1rem; flex-wrap: wrap;
      background: #fff; border-radius: 10px;
      box-shadow: 0 1px 6px rgba(0,0,0,0.07);
      padding: 0.75rem 1.25rem;
    }
    .compare-toolbar__label { font-size: 0.75rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.05em; }
    .compare-actions { display: flex; gap: 0.5rem; margin-left: auto; }

    /* ── Diff legend ── */
    .diff-legend { display: flex; gap: 0.75rem; margin-left: auto; }
    .diff-legend__item { font-size: 0.72rem; font-weight: 700; padding: 0.15rem 0.5rem; border-radius: 4px; }
    .diff-legend__item--add    { background: #d1fae5; color: #065f46; }
    .diff-legend__item--remove { background: #fee2e2; color: #991b1b; }

    /* ── Full-width compare card ── */
    .compare-card--full { grid-column: span 2; max-height: none; }

    /* ── Diff view ── */
    .diff-view {
      padding: 1.25rem 1.5rem; font-family: 'Consolas','Monaco',monospace;
      font-size: 0.8rem; line-height: 1.8; overflow-y: auto; max-height: 600px;
    }
    :host ::ng-deep .diff-view .diff-line { display: block; padding: 0.05rem 0.5rem; border-radius: 3px; margin: 0.05rem 0; }
    :host ::ng-deep .diff-view .diff-add    { background: #d1fae5; color: #065f46; }
    :host ::ng-deep .diff-view .diff-remove { background: #fee2e2; color: #991b1b; text-decoration: line-through; opacity: 0.8; }
    :host ::ng-deep .diff-view .diff-same   { color: #555; }

    /* ── Full doc preview ── */
    .doc-preview--full { max-height: 700px; }

    /* ── Side-by-side inline diff highlights ── */
    :host ::ng-deep .doc-preview .hl-line-add {
      display: block;
      background: rgba(16, 185, 129, 0.09);
      border-left: 3px solid #10b981;
      margin-left: -1rem;
      padding-left: 1rem;
      border-radius: 0 4px 4px 0;
    }
    :host ::ng-deep .doc-preview .hl-line-change {
      display: block;
      background: rgba(245, 158, 11, 0.07);
      border-left: 3px solid #f59e0b;
      margin-left: -1rem;
      padding-left: 1rem;
      border-radius: 0 4px 4px 0;
    }
    :host ::ng-deep .doc-preview mark.hl-word {
      background: #fef08a;
      color: #713f12;
      border-radius: 2px;
      padding: 0 2px;
      font-style: normal;
    }
    .hl-legend { display: flex; gap: 0.5rem; align-items: center; font-size: 0.7rem; }
    .hl-legend__dot { display: inline-block; width: 8px; height: 8px; border-radius: 50%; }
    .hl-legend__dot--add    { background: #10b981; }
    .hl-legend__dot--change { background: #f59e0b; }
    .hl-legend__dot--word   { background: #fef08a; border: 1px solid #ca8a04; }

    /* ── Critical alert ── */
    .critical-alert { display: flex; gap: 1rem; background: #fff7ed; border: 1.5px solid #fb923c; border-radius: 10px; padding: 1rem 1.25rem; margin-bottom: 1rem; }
    .critical-alert__icon { font-size: 1.25rem; flex-shrink: 0; line-height: 1; padding-top: 0.1rem; }
    .critical-alert__body { flex: 1; }
    .critical-alert__body strong { font-size: 0.875rem; color: #9a3412; display: block; margin-bottom: 0.3rem; }
    .critical-alert__body p { margin: 0; font-size: 0.82rem; color: #7c2d12; line-height: 1.55; }
    .critical-alert__body em { font-style: normal; font-weight: 700; }

    /* ── Job insights ── */
    .insights-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem; border-top: 3px solid #6366f1; }
    .insights__title { margin: 0 0 0.875rem; font-size: 0.9rem; font-weight: 700; color: #1e1e2e; }
    .insights-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .insights-section { display: flex; flex-direction: column; gap: 0.4rem; }
    .insights-section--full { grid-column: span 2; }
    .insights-section__label { font-size: 0.7rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.06em; }
    .chip--tech { background: #ede9fe; color: #4f46e5; }
    .chip--soft { background: #fce7f3; color: #9d174d; }
    .chip--exp  { background: #fef3c7; color: #92400e; }
    .insights-list { margin: 0.25rem 0 0; padding-left: 1.1rem; display: flex; flex-direction: column; gap: 0.25rem; }
    .insights-list li { font-size: 0.8rem; color: #555; line-height: 1.5; }

    /* ── Gap assessment table ── */
    .gap-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem; }
    .gap-card__title { margin: 0 0 0.2rem; font-size: 0.9rem; font-weight: 700; color: #1e1e2e; }
    .gap-card__subtitle { margin: 0 0 0.875rem; font-size: 0.78rem; color: #888; }
    .gap-table-wrap { overflow-x: auto; }
    .gap-table { width: 100%; border-collapse: collapse; font-size: 0.82rem; }
    .gap-table th { text-align: left; padding: 0.45rem 0.875rem; font-size: 0.7rem; font-weight: 700; color: #888; text-transform: uppercase; letter-spacing: 0.05em; border-bottom: 1.5px solid #f0f0f5; }
    .gap-table td { padding: 0.6rem 0.875rem; border-bottom: 1px solid #f3f4f6; vertical-align: top; line-height: 1.4; }
    .gap-table tr:last-child td { border-bottom: none; }
    .gap-table tr:hover td { background: #f8f8fb; }
    .gap-req { font-weight: 500; color: #1e1e2e; max-width: 240px; }
    .gap-profile { color: #666; max-width: 280px; }
    .gap-badge { display: inline-block; padding: 0.18rem 0.55rem; border-radius: 99px; font-size: 0.7rem; font-weight: 700; white-space: nowrap; }
    .gap-badge--strong   { background: #d1fae5; color: #065f46; }
    .gap-badge--moderate { background: #fef3c7; color: #92400e; }
    .gap-badge--critical { background: #fee2e2; color: #991b1b; }
    .gap-badge--weak     { background: #f3f4f6; color: #6b7280; }
    .gap-legend { margin-top: 0.875rem; padding-top: 0.75rem; border-top: 1px solid #f0f0f5; font-size: 0.75rem; color: #888; display: flex; align-items: center; gap: 0.4rem; flex-wrap: wrap; }
    .gap-related-prefix { font-size: 0.68rem; font-weight: 700; color: #92400e; text-transform: uppercase; letter-spacing: 0.04em; margin-right: 0.2rem; }

    /* ── Self-training impact panel ── */
    .training-card {
      background: #fff;
      border-radius: 12px;
      border-left: 4px solid #667eea;
      box-shadow: 0 1px 6px rgba(0,0,0,0.07);
      padding: 1.1rem 1.25rem;
    }
    .training-card__header { display: flex; align-items: center; justify-content: space-between; margin-bottom: 0.85rem; }
    .training-card__title { font-size: 0.88rem; font-weight: 700; color: #1e1e2e; }
    .training-card__badge {
      font-size: 0.65rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.06em;
      padding: 0.15rem 0.45rem; border-radius: 10px;
      background: #e0e7ff; color: #4338ca;
    }
    .training-rows { display: flex; flex-direction: column; gap: 0.6rem; }
    .training-row { display: flex; align-items: flex-start; gap: 0.75rem; }
    .training-row__label {
      font-size: 0.72rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em;
      padding: 0.2rem 0.5rem; border-radius: 6px; white-space: nowrap; flex-shrink: 0; min-width: 110px; text-align: center;
    }
    .training-row__label--new    { background: #fef3c7; color: #92400e; }
    .training-row__label--resume { background: #d1fae5; color: #065f46; }
    .training-row__label--memory { background: #ede9fe; color: #4c1d95; }
    .training-row__label--ai     { background: #dbeafe; color: #1e40af; }
    .training-chips { display: flex; flex-wrap: wrap; gap: 0.35rem; }
    .training-chip {
      font-size: 0.75rem; padding: 0.15rem 0.5rem; border-radius: 10px; font-weight: 500;
    }
    .training-chip--new    { background: #fef3c7; color: #92400e; }
    .training-chip--resume { background: #d1fae5; color: #065f46; }
    .training-chip--memory { background: #ede9fe; color: #4c1d95; }
    .training-chip--ai     { background: #dbeafe; color: #1e40af; }
    .training-chip--more   { background: #f3f4f6; color: #6b7280; }

    /* ── Classified skills by category ── */
    .classified-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem; }
    .classified-title { margin: 0 0 1rem; font-size: 0.9rem; font-weight: 700; color: #1e1e2e; }
    .classified-grid { display: flex; flex-direction: column; gap: 0.65rem; }
    .cat-group { display: flex; align-items: flex-start; gap: 0.75rem; }
    .cat-label { flex-shrink: 0; width: 110px; text-align: right; font-size: 0.68rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em; padding: 0.2rem 0.55rem; border-radius: 99px; }
    .cat-label--language     { background: #ede9fe; color: #4f46e5; }
    .cat-label--framework    { background: #dbeafe; color: #1d4ed8; }
    .cat-label--database     { background: #fce7f3; color: #9d174d; }
    .cat-label--cloud        { background: #e0f2fe; color: #0369a1; }
    .cat-label--devops       { background: #fef3c7; color: #92400e; }
    .cat-label--ai              { background: #f0fdf4; color: #166534; }
    .cat-label--dataengineering { background: #fff1f2; color: #9f1239; }
    .cat-label--security        { background: #fef2f2; color: #b91c1c; }
    .cat-label--tool            { background: #f3f4f6; color: #374151; }
    .cat-label--testing      { background: #fff7ed; color: #9a3412; }
    .cat-label--architecture { background: #fdf4ff; color: #7e22ce; }
    .cat-label--messaging    { background: #ecfdf5; color: #065f46; }
    .cat-label--other        { background: #f9fafb; color: #6b7280; }
    .cat-chips { display: flex; flex-wrap: wrap; gap: 0.35rem; flex: 1; }
    .cat-chip { font-size: 0.75rem; font-weight: 500; color: #1e1e2e; background: #f3f4f6; border-radius: 6px; padding: 0.18rem 0.55rem; border: 1px solid #e5e7eb; }

    /* ── Project metadata labels ── */
    :host ::ng-deep .doc-preview .proj-label { margin: 0.25rem 0; font-size: 0.8rem; line-height: 1.5; }
    :host ::ng-deep .doc-preview .proj-label__key { font-weight: 700; color: #1e1e2e; }
    :host ::ng-deep .doc-preview .proj-label__val { color: #444; }
    :host ::ng-deep .doc-preview .resp-heading {
      font-size: 0.75rem; font-weight: 700; letter-spacing: 0.08em;
      text-transform: uppercase; color: #6366f1;
      margin: 0.6rem 0 0.25rem 0.5rem;
    }

    /* ── File upload ── */
    .header-actions { display: flex; align-items: center; gap: 0.5rem; flex-wrap: wrap; }
    .upload-btn {
      display: inline-flex; align-items: center; gap: 0.3rem;
      padding: 0.25rem 0.65rem; border-radius: 6px;
      font-size: 0.72rem; font-weight: 600; color: #4f46e5;
      background: #ede9fe; border: 1px solid #c4b5fd;
      cursor: pointer; transition: background 0.15s;
      white-space: nowrap;
    }
    .upload-btn:hover { background: #ddd6fe; }
    .upload-icon { width: 13px; height: 13px; flex-shrink: 0; }
    .upload-error {
      padding: 0.5rem 1rem; font-size: 0.78rem; color: #92400e;
      background: #fffbeb; border-bottom: 1px solid #fde68a;
    }
    .upload-parsing {
      padding: 0.5rem 1rem; font-size: 0.78rem; color: #4f46e5;
      background: #ede9fe; border-bottom: 1px solid #c4b5fd;
    }

    /* ── Multi-role button ── */
    .btn-multirole {
      padding: 0.75rem 1.5rem; background: #fff;
      color: #4f46e5; border: 2px solid #6366f1; border-radius: 8px;
      font-size: 0.9rem; font-weight: 700; cursor: pointer;
      display: flex; align-items: center; gap: 0.5rem;
      transition: all 0.15s;
    }
    .btn-multirole:hover:not(:disabled) { background: #ede9fe; }
    .btn-multirole:disabled { opacity: 0.5; cursor: not-allowed; }
    .spinner--dark { border-color: #4f46e5; border-top-color: transparent; }

    /* ── Multi-role section ── */
    .multirole-section { margin-bottom: 1.5rem; }
    .multirole-header { margin-bottom: 1rem; }
    .multirole-title { margin: 0 0 0.25rem; font-size: 1.2rem; color: #1e1e2e; }
    .multirole-subtitle { margin: 0; font-size: 0.85rem; color: #666; }

    /* ── Role cards ── */
    .role-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 1rem; }
    .role-card {
      background: #fff; border-radius: 12px;
      box-shadow: 0 1px 6px rgba(0,0,0,0.07);
      border: 1.5px solid #e5e7eb;
      padding: 1rem 1.1rem; display: flex; flex-direction: column;
      gap: 0.65rem; position: relative;
    }
    .role-card--best { border-color: #6366f1; box-shadow: 0 0 0 3px rgba(99,102,241,0.12); }
    .best-badge {
      position: absolute; top: -10px; left: 1rem;
      background: #6366f1; color: #fff;
      font-size: 0.65rem; font-weight: 700; padding: 0.15rem 0.55rem;
      border-radius: 99px; letter-spacing: 0.04em; text-transform: uppercase;
    }
    .role-card__header { display: flex; justify-content: space-between; align-items: flex-start; }
    .role-name { font-size: 0.95rem; font-weight: 700; color: #1e1e2e; }
    .role-scores { display: flex; flex-direction: column; align-items: flex-end; gap: 0.2rem; }
    .role-score-ats {
      font-size: 0.8rem; font-weight: 800; padding: 0.15rem 0.5rem;
      border-radius: 6px;
    }
    .score-high  { background: #d1fae5; color: #065f46; }
    .score-mid   { background: #fef3c7; color: #92400e; }
    .score-low   { background: #fee2e2; color: #991b1b; }
    .role-score-fit { font-size: 0.72rem; color: #888; }
    .role-strengths { display: flex; flex-wrap: wrap; gap: 0.3rem; }
    .strength-chip {
      font-size: 0.72rem; font-weight: 600; padding: 0.15rem 0.45rem;
      background: #ede9fe; color: #4f46e5; border-radius: 6px;
    }
    .role-card__actions { display: flex; gap: 0.5rem; flex-wrap: wrap; }
    .role-btn {
      padding: 0.35rem 0.75rem; border-radius: 6px; font-size: 0.75rem;
      font-weight: 600; cursor: pointer; border: 1.5px solid; transition: opacity 0.12s;
    }
    .role-btn:hover { opacity: 0.8; }
    .role-btn--view { background: #f3f4f6; color: #374151; border-color: #e5e7eb; }
    .role-btn--doc  { background: #dbeafe; color: #1d4ed8; border-color: #93c5fd; }
    .role-btn--txt  { background: #d1fae5; color: #065f46; border-color: #6ee7b7; }
    .role-resume-preview {
      border-top: 1px solid #f0f0f5; padding-top: 0.75rem;
      max-height: 500px; overflow-y: auto;
      font-size: 0.78rem; line-height: 1.6; color: #333;
    }

    /* ── Skill Coverage Analysis ── */
    .coverage-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem; }
    .coverage-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1rem; }
    .coverage-title { margin: 0; font-size: 0.9rem; font-weight: 700; color: #1e1e2e; }
    .coverage-summary { display: flex; gap: 0.5rem; }
    .cov-stat { padding: 0.2rem 0.65rem; border-radius: 99px; font-size: 0.72rem; font-weight: 700; }
    .cov-stat--direct  { background: #d1fae5; color: #065f46; }
    .cov-stat--partial { background: #fef3c7; color: #92400e; }
    .cov-stat--gap     { background: #fee2e2; color: #991b1b; }
    .coverage-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 0.875rem; }
    .cov-section { border-radius: 8px; padding: 0.75rem; display: flex; flex-direction: column; gap: 0.4rem; }
    .cov-section--direct  { background: #f0fdf4; border: 1px solid #bbf7d0; }
    .cov-section--partial { background: #fffbeb; border: 1px solid #fde68a; }
    .cov-section--gap     { background: #fef2f2; border: 1px solid #fecaca; }
    .cov-section__label { font-size: 0.68rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.06em; margin-bottom: 0.2rem; }
    .cov-section--direct  .cov-section__label { color: #065f46; }
    .cov-section--partial .cov-section__label { color: #92400e; }
    .cov-section--gap     .cov-section__label { color: #991b1b; }
    .cov-item { display: flex; flex-direction: column; gap: 0.1rem; padding: 0.3rem 0; border-bottom: 1px solid rgba(0,0,0,0.05); }
    .cov-item:last-child { border-bottom: none; }
    .cov-skill { font-size: 0.78rem; font-weight: 600; color: #1e1e2e; }
    .cov-evidence { font-size: 0.7rem; color: #666; line-height: 1.4; font-style: italic; }
    .cov-badge { display: inline-block; padding: 0.1rem 0.45rem; border-radius: 99px; font-size: 0.62rem; font-weight: 700; letter-spacing: 0.04em; text-transform: uppercase; }
    .cov-badge--semantic { background: #ede9fe; color: #5b21b6; border: 1px solid #c4b5fd; }
  `],
})
export class ResumeComponent implements OnInit {
  private readonly resumeService = inject(ResumeService);
  private readonly sanitizer     = inject(DomSanitizer);

  readonly resumeText     = signal('');
  readonly rawJobText     = signal('');
  readonly inputMode      = signal<InputMode>('job');
  readonly selectedJobId  = signal<string | null>(null);
  readonly pageState      = signal<PageState>('idle');
  readonly result         = signal<OptimizeResumeResult | null>(null);
  readonly jobs           = signal<JobPickerItem[]>([]);
  readonly jobSearchQuery = signal('');
  readonly copiedKey      = signal<string | null>(null);
  readonly resumeView     = signal<'edit' | 'preview'>('edit');
  readonly origView       = signal<'text' | 'doc'>('text');
  readonly tailView       = signal<'text' | 'doc'>('doc');
  readonly compareMode    = signal<'side' | 'diff' | 'tailored'>('side');
  // readonly versions    = signal<ResumeVersionSummary[]>([]);

  // ── File upload state ──────────────────────────────────────────────────
  readonly uploadFileName = signal<string | null>(null);
  readonly uploadError    = signal<string | null>(null);
  readonly uploadParsing  = signal(false);

  // ── Multi-role state ───────────────────────────────────────────────────
  readonly multiRoleResult  = signal<MultiRoleOptimizeResult | null>(null);
  readonly multiRoleState   = signal<'idle' | 'loading' | 'done' | 'error'>('idle');
  readonly expandedRoleName = signal<string | null>(null);

  readonly sortedVariants = computed(() =>
    [...(this.multiRoleResult()?.variants ?? [])]
      .sort((a, b) => b.atsScore - a.atsScore)
  );

  readonly resumeHtml  = computed(() => this.formatResumeHtml(this.resumeText()));
  readonly tailoredHtml = computed(() => {
    const r = this.result();
    return r ? this.formatResumeHtml(r.tailoredResume || this.resumeText()) : this.sanitizer.bypassSecurityTrustHtml('');
  });

  readonly tailoredHtmlHighlighted = computed(() => {
    const r = this.result();
    if (!r) return this.sanitizer.bypassSecurityTrustHtml('');
    return this.buildHighlightedTailoredHtml(this.resumeText(), r.tailoredResume || this.resumeText());
  });
  readonly diffHtml = computed(() => {
    const r = this.result();
    if (!r) return this.sanitizer.bypassSecurityTrustHtml('');
    return this.buildDiffHtml(this.resumeText(), r.tailoredResume || this.resumeText());
  });

  readonly canOptimize = computed(() => {
    if (this.resumeText().trim().length < 50) return false;
    if (this.inputMode() === 'job') return this.selectedJobId() !== null;
    return this.rawJobText().trim().length > 50;
  });

  readonly scoreDelta = computed(() => {
    const r = this.result();
    return r ? r.matchScoreAfter - r.matchScoreBefore : 0;
  });

  readonly hasTrainingActivity = computed(() => {
    const t = this.result()?.training;
    if (!t) return false;
    return t.newSkillsFromJd.length > 0 ||
           t.newSkillsFromResume.length > 0 ||
           t.memoryInjectedSkills.length > 0 ||
           t.aiVerifiedSkills.length > 0;
  });

  readonly criticalGaps = computed(() =>
    (this.result()?.gapAssessment ?? []).filter(g => g.gapLevel === 'Critical')
  );

  // Ordered category display list
  readonly categoryOrder: SkillCategory[] = [
    'Language', 'Framework', 'Database', 'Cloud', 'DevOps',
    'AI', 'DataEngineering', 'Security',
    'Architecture', 'Messaging', 'Testing', 'Tool', 'Other',
  ];

  readonly classifiedByCategory = computed(() => {
    const skills = this.result()?.classifiedSkills ?? [];
    if (skills.length === 0) return null;
    const map = new Map<SkillCategory, string[]>();
    for (const cs of skills) {
      if (!map.has(cs.category)) map.set(cs.category, []);
      map.get(cs.category)!.push(cs.skill);
    }
    return this.categoryOrder
      .filter(cat => map.has(cat))
      .map(cat => ({ category: cat, skills: map.get(cat)! }));
  });

  readonly coverageStats = computed(() => {
    const items = this.result()?.skillCoverage?.skillCoverage ?? [];
    if (items.length === 0) return null;
    return {
      direct:  items.filter((i: SkillCoverageItem) => i.coverage === 'DIRECT'),
      partial: items.filter((i: SkillCoverageItem) => i.coverage === 'PARTIAL'),
      gap:     items.filter((i: SkillCoverageItem) => i.coverage === 'GAP'),
    };
  });

  gapLevelOrder: Record<string, number> = { Critical: 0, Moderate: 1, Weak: 2, Strong: 3 };

  sortedGapAssessment = computed(() =>
    [...(this.result()?.gapAssessment ?? [])].sort(
      (a, b) => (this.gapLevelOrder[a.gapLevel] ?? 9) - (this.gapLevelOrder[b.gapLevel] ?? 9)
    )
  );

  private formatResumeHtml(text: string): SafeHtml {
    if (!text?.trim()) return this.sanitizer.bypassSecurityTrustHtml('');

    const sectionKeywords = [
      'summary', 'objective', 'profile', 'experience', 'work experience',
      'employment', 'education', 'skills', 'technical skills', 'certifications',
      'projects', 'achievements', 'awards', 'languages', 'interests',
      'professional experience', 'qualifications',
      'personal profile', 'declaration', 'educational qualification'
    ];

    // Action verbs that start responsibility bullets (when bullet marker is missing)
    const actionVerbs = /^(designed|developed|implemented|built|led|architected|delivered|created|established|managed|maintained|optimised|optimized|integrated|deployed|migrated|configured|automated|improved|reduced|increased|streamlined|refactored|resolved|analysed|analyzed|collaborated|coordinated|mentored|reviewed|introduced|enabled|supported|ensured|defined|extended|modelled|modeled|contributed|enhanced|provided|handled|worked|established|set up|wrote|tested|documented|upgraded|monitored|produced|drove|facilitated|standardised|standardized)\b/i;

    const lines = text.split('\n');
    const html: string[] = [];
    let inResponsibilities = false;

    for (let i = 0; i < lines.length; i++) {
      const raw = lines[i];
      const trimmed = raw.trim();

      if (!trimmed) {
        html.push('<div style="height:0.4rem"></div>');
        continue;
      }

      // RESPONSIBILITIES header — render as sub-heading, enter bullet mode
      if (/^RESPONSIBILITIES[-–]?\s*$/i.test(trimmed)) {
        html.push(`<div class="resp-heading">${this.escape(trimmed.replace(/[-–]+$/, '').trim())}</div>`);
        inResponsibilities = true;
        continue;
      }

      // Detect section heading: ALL CAPS line, or known keyword + optional colon
      const lower = trimmed.toLowerCase().replace(/:$/, '');
      const isAllCaps = trimmed === trimmed.toUpperCase() && trimmed.length > 3 && /[A-Z]/.test(trimmed);
      const isKeyword = sectionKeywords.includes(lower);

      if (isAllCaps || isKeyword) {
        inResponsibilities = false;
        html.push(`<div class="section-heading">${this.escape(trimmed.replace(/:$/, ''))}</div>`);
        continue;
      }

      // Project metadata labels: "Project Title :", "Role :", "Company :", etc.
      const projectLabelMatch = trimmed.match(/^(Project\s*#?\d*|Project\s+Title|Project\s+Outline|Project\s+Description|Role|Company|Client|Technologies|Team\s+Size)\s*:/i);
      if (projectLabelMatch) {
        inResponsibilities = false;
        const rest = trimmed.slice(projectLabelMatch[0].length).trim();
        html.push(
          `<div class="proj-label"><span class="proj-label__key">${this.escape(projectLabelMatch[0])}</span>` +
          (rest ? ` <span class="proj-label__val">${this.escape(rest)}</span>` : '') +
          `</div>`
        );
        continue;
      }

      // Explicit bullet markers: •, Ø, -, *, ■, ◆, or number+dot
      const bulletMatch = trimmed.match(/^[Ø•\-\*\u25a0\u2022\u25c6◆](.+)/) || trimmed.match(/^\d+\.\s+(.+)/);
      if (bulletMatch) {
        const content = bulletMatch[1]?.trim() || trimmed.slice(1).trim();
        html.push(`<div class="resume-bullet">${this.escape(content)}</div>`);
        continue;
      }

      // Action-verb lines inside a RESPONSIBILITIES block — auto-bullet
      if (inResponsibilities && actionVerbs.test(trimmed)) {
        html.push(`<div class="resume-bullet">${this.escape(trimmed)}</div>`);
        continue;
      }

      // Job title / company lines — bold if short and title-case-ish
      const wordCount = trimmed.split(/\s+/).length;
      if (wordCount <= 8 && /[A-Z]/.test(trimmed[0]) && !trimmed.endsWith('.') && i < lines.length - 1) {
        const next = lines[i + 1]?.trim() || '';
        const looksLikeJobBlock = /\d{4}|present|current|till date|pvt|ltd|inc|llc/i.test(trimmed + next);
        if (looksLikeJobBlock) {
          html.push(`<div class="job-title">${this.escape(trimmed)}</div>`);
          continue;
        }
      }

      // Date / meta lines
      if (/\d{4}|jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec/i.test(trimmed) && wordCount <= 10) {
        html.push(`<div class="job-meta">${this.escape(trimmed)}</div>`);
        continue;
      }

      html.push(`<div class="resume-para">${this.escape(trimmed)}</div>`);
    }

    return this.sanitizer.bypassSecurityTrustHtml(html.join(''));
  }

  private buildDiffHtml(original: string, tailored: string): SafeHtml {
    const origLines = original.split('\n');
    const tailLines = tailored.split('\n');

    // Simple LCS-based line diff
    const m = origLines.length;
    const n = tailLines.length;

    // Build LCS table
    const dp: number[][] = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 1; i <= m; i++)
      for (let j = 1; j <= n; j++)
        dp[i][j] = origLines[i-1].trim() === tailLines[j-1].trim()
          ? dp[i-1][j-1] + 1
          : Math.max(dp[i-1][j], dp[i][j-1]);

    // Backtrack to get diff
    const html: string[] = [];
    let i = m, j = n;
    const ops: { type: 'same' | 'add' | 'remove'; text: string }[] = [];

    while (i > 0 || j > 0) {
      if (i > 0 && j > 0 && origLines[i-1].trim() === tailLines[j-1].trim()) {
        ops.unshift({ type: 'same', text: tailLines[j-1] });
        i--; j--;
      } else if (j > 0 && (i === 0 || dp[i][j-1] >= dp[i-1][j])) {
        ops.unshift({ type: 'add', text: tailLines[j-1] });
        j--;
      } else {
        ops.unshift({ type: 'remove', text: origLines[i-1] });
        i--;
      }
    }

    for (const op of ops) {
      const text = this.escape(op.text) || '&nbsp;';
      if (op.type === 'add')
        html.push(`<span class="diff-line diff-add">+ ${text}</span>`);
      else if (op.type === 'remove')
        html.push(`<span class="diff-line diff-remove">− ${text}</span>`);
      else
        html.push(`<span class="diff-line diff-same">&nbsp; ${text}</span>`);
    }

    return this.sanitizer.bypassSecurityTrustHtml(html.join(''));
  }

  private escape(s: string): string { return this.escapeHtml(s); }

  // ── File upload ────────────────────────────────────────────────────────

  async uploadResume(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file  = input.files?.[0];
    if (!file) return;

    // Reset state
    this.uploadError.set(null);
    this.uploadParsing.set(true);
    this.uploadFileName.set(null);

    const ext = file.name.split('.').pop()?.toLowerCase() ?? '';

    try {
      if (ext === 'txt') {
        const text = await file.text();
        this.resumeText.set(text.trim());
        this.uploadFileName.set(file.name);
        this.resumeView.set('edit');
        return;
      }

      if (ext === 'docx' || ext === 'doc') {
        // Dynamic import keeps mammoth out of the initial bundle
        const mammoth = await import('mammoth');
        const arrayBuffer = await file.arrayBuffer();
        const result = await mammoth.extractRawText({ arrayBuffer });
        if (!result.value.trim()) {
          this.uploadError.set('Word document appears empty. Try saving as .txt and uploading again.');
          return;
        }
        this.resumeText.set(normalizeDocxText(result.value));
        this.uploadFileName.set(file.name);
        this.resumeView.set('edit');
        return;
      }

      if (ext === 'pdf') {
        const pdfjsLib = await import('pdfjs-dist');
        // Point the worker at the bundled worker file served from node_modules
        pdfjsLib.GlobalWorkerOptions.workerSrc =
            new URL('pdfjs-dist/build/pdf.worker.min.mjs', import.meta.url).toString();

        const arrayBuffer = await file.arrayBuffer();
        const pdf = await pdfjsLib.getDocument({ data: arrayBuffer }).promise;

        const pageTexts: string[] = [];
        for (let p = 1; p <= pdf.numPages; p++) {
          const page    = await pdf.getPage(p);
          const content = await page.getTextContent();
          const pageStr = content.items
            .map((item: any) => ('str' in item ? item.str : ''))
            .join(' ');
          pageTexts.push(pageStr);
        }

        const extracted = pageTexts.join('\n').trim();
        if (!extracted) {
          this.uploadError.set('Could not extract text from this PDF. It may be a scanned image. Try a .docx version.');
          return;
        }
        this.resumeText.set(normalizePdfText(extracted));
        this.uploadFileName.set(file.name);
        this.resumeView.set('edit');
        return;
      }

      this.uploadError.set(`Unsupported file type ".${ext}". Upload a .txt, .docx, or .pdf file.`);

    } catch (err) {
      this.uploadError.set('Could not read the file. Try saving your resume as .txt and uploading again.');
      console.error('Resume upload error:', err);
    } finally {
      this.uploadParsing.set(false);
      // Reset the input so the same file can be re-uploaded after edits
      input.value = '';
    }
  }

  private jobSearchTimer: ReturnType<typeof setTimeout> | null = null;

  onJobSearch(query: string): void {
    this.jobSearchQuery.set(query);
    if (this.jobSearchTimer) clearTimeout(this.jobSearchTimer);
    this.jobSearchTimer = setTimeout(() => {
      this.resumeService.getJobs(query || undefined).subscribe({ next: (j) => this.jobs.set(j) });
    }, 350);
  }

  selectJob(job: JobPickerItem): void {
    this.selectedJobId.set(job.id);
    if (job.tailoredResume && !this.resumeText().trim()) {
      this.resumeText.set(job.tailoredResume);
    }
  }

  ngOnInit(): void {
    this.resumeService.getJobs().subscribe({ next: (j) => this.jobs.set(j) });
    // this.resumeService.getVersions().subscribe({ next: (v) => this.versions.set(v) });
  }

  optimize(): void {
    if (!this.canOptimize()) return;
    this.pageState.set('optimizing');
    this.result.set(null);

    const req = this.inputMode() === 'job'
      ? { resumeText: this.resumeText(), jobId: this.selectedJobId()! }
      : { resumeText: this.resumeText(), rawJobText: this.rawJobText() };

    this.resumeService.optimize(req).subscribe({
      next: (res) => {
        this.result.set(res);
        this.pageState.set('done');
        this.compareMode.set('side');
        // this.resumeService.getVersions().subscribe({ next: (v) => this.versions.set(v) });
      },
      error: () => this.pageState.set('error'),
    });
  }

  // ── Multi-role generation ──────────────────────────────────────────────

  generateMultiRole(): void {
    if (this.resumeText().trim().length < 50) return;
    this.multiRoleState.set('loading');
    this.multiRoleResult.set(null);
    this.expandedRoleName.set(null);

    const req = {
      resumeText: this.resumeText(),
      jobId:      this.inputMode() === 'job'   ? (this.selectedJobId() ?? undefined) : undefined,
      rawJobText: this.inputMode() === 'paste' ? this.rawJobText()                   : undefined,
      topN: 3,
    };

    this.resumeService.multiRoleOptimize(req).subscribe({
      next: (res) => {
        this.multiRoleResult.set(res);
        this.multiRoleState.set('done');
      },
      error: () => this.multiRoleState.set('error'),
    });
  }

  toggleRoleExpand(roleName: string): void {
    this.expandedRoleName.set(
      this.expandedRoleName() === roleName ? null : roleName
    );
  }

  formatRoleHtml(text: string): import('@angular/platform-browser').SafeHtml {
    return this.formatResumeHtml(text);
  }

  downloadRoleDoc(variant: RoleVariantResult): void {
    const html  = this.buildWordHtml(variant.tailoredResume);
    const blob  = new Blob([html], { type: 'application/msword' });
    const url   = URL.createObjectURL(blob);
    const a     = document.createElement('a');
    a.href      = url;
    a.download  = `Resume_${variant.roleName}.doc`;
    a.click();
    URL.revokeObjectURL(url);
  }

  downloadRoleTxt(variant: RoleVariantResult): void {
    const blob = new Blob([variant.tailoredResume], { type: 'text/plain' });
    const url  = URL.createObjectURL(blob);
    const a    = document.createElement('a');
    a.href     = url;
    a.download = `Resume_${variant.roleName}.txt`;
    a.click();
    URL.revokeObjectURL(url);
  }

  copy(text: string, key: string): void {
    navigator.clipboard.writeText(text).then(() => {
      this.copiedKey.set(key);
      setTimeout(() => this.copiedKey.set(null), 2000);
    });
  }

  downloadTxt(text: string): void {
    this.triggerDownload(
      new Blob([text], { type: 'text/plain;charset=utf-8' }),
      'tailored-resume.txt'
    );
  }

  downloadDoc(text: string): void {
    const html = this.buildWordHtml(text);
    this.triggerDownload(
      new Blob([html], { type: 'application/msword;charset=utf-8' }),
      'tailored-resume.doc'
    );
  }

  private triggerDownload(blob: Blob, filename: string): void {
    const url = URL.createObjectURL(blob);
    const a   = document.createElement('a');
    a.href     = url;
    a.download = filename;
    a.click();
    URL.revokeObjectURL(url);
  }

  /** Converts plain-text resume to Word-compatible HTML (.doc) */
  private buildWordHtml(text: string): string {
    const sectionKeywords = [
      'summary','objective','profile','experience','work experience',
      'employment','education','skills','technical skills','certifications',
      'projects','achievements','awards','languages','interests',
      'professional experience','qualifications','declaration','educational qualification'
    ];

    const lines = text.split('\n');
    const body: string[] = [];
    let inResponsibilities = false;

    for (const raw of lines) {
      const t = raw.trim();

      if (!t) { body.push('<p style="margin:2pt 0"></p>'); continue; }

      // RESPONSIBILITIES sub-heading
      if (/^RESPONSIBILITIES[-–]?\s*$/i.test(t)) {
        body.push(`<p style="font-size:9pt;font-weight:bold;letter-spacing:1pt;
                   text-transform:uppercase;color:#6366f1;margin:8pt 0 3pt 8pt">
                   ${this.escapeHtml(t.replace(/[-–]+$/, '').trim())}</p>`);
        inResponsibilities = true;
        continue;
      }

      // Section headings
      const lower = t.toLowerCase().replace(/:$/, '');
      const isAllCaps = t === t.toUpperCase() && t.length > 3 && /[A-Z]/.test(t);
      const isKeyword = sectionKeywords.includes(lower);
      if (isAllCaps || isKeyword) {
        inResponsibilities = false;
        body.push(`<p style="font-size:9pt;font-weight:bold;letter-spacing:1.5pt;
                   text-transform:uppercase;border-bottom:1pt solid #1e1e2e;
                   padding-bottom:2pt;margin:10pt 0 4pt">
                   ${this.escapeHtml(t.replace(/:$/, ''))}</p>`);
        continue;
      }

      // Project metadata labels
      const labelMatch = t.match(/^(Project\s*#?\d*|Project\s+Title|Project\s+Outline|Project\s+Description|Role|Company|Client|Technologies|Team\s+Size)\s*:/i);
      if (labelMatch) {
        inResponsibilities = false;
        const rest = t.slice(labelMatch[0].length).trim();
        body.push(`<p style="font-size:9.5pt;margin:3pt 0">
                   <strong>${this.escapeHtml(labelMatch[0])}:</strong>
                   ${rest ? ' ' + this.escapeHtml(rest) : ''}</p>`);
        continue;
      }

      // Bullet lines
      const bulletMatch = t.match(/^[Ø•\-\*\u25a0\u2022◆](.+)/) || t.match(/^\d+\.\s+(.+)/);
      if (bulletMatch) {
        const content = (bulletMatch[1] ?? t.slice(1)).trim();
        body.push(`<p style="font-size:9.5pt;margin:2pt 0;padding-left:16pt;text-indent:-8pt">
                   <span style="color:#6366f1;font-weight:bold">•</span>
                   &nbsp;${this.escapeHtml(content)}</p>`);
        continue;
      }

      // Action-verb lines inside RESPONSIBILITIES — auto-bullet
      const actionVerbs = /^(designed|developed|implemented|built|led|architected|delivered|created|managed|maintained|optimised|optimized|integrated|deployed|migrated|configured|automated|improved|reduced|increased|streamlined|refactored|resolved|analysed|analyzed|collaborated|mentored|reviewed|introduced|enabled|supported|defined|contributed|enhanced|drove|standardised|standardized)\b/i;
      if (inResponsibilities && actionVerbs.test(t)) {
        body.push(`<p style="font-size:9.5pt;margin:2pt 0;padding-left:16pt;text-indent:-8pt">
                   <span style="color:#6366f1;font-weight:bold">•</span>
                   &nbsp;${this.escapeHtml(t)}</p>`);
        continue;
      }

      // Short bold title-case lines (job title / project number)
      const wordCount = t.split(/\s+/).length;
      if (wordCount <= 6 && /^[A-Z#]/.test(t) && !t.endsWith('.')) {
        body.push(`<p style="font-size:10pt;font-weight:bold;margin:6pt 0 1pt">
                   ${this.escapeHtml(t)}</p>`);
        continue;
      }

      // Default paragraph
      body.push(`<p style="font-size:9.5pt;margin:2pt 0">${this.escapeHtml(t)}</p>`);
    }

    return `
<html xmlns:o="urn:schemas-microsoft-com:office:office"
      xmlns:w="urn:schemas-microsoft-com:office:word"
      xmlns="http://www.w3.org/TR/REC-html40">
<head>
  <meta charset="utf-8">
  <title>Tailored Resume</title>
  <!--[if gte mso 9]>
  <xml><w:WordDocument><w:View>Print</w:View><w:Zoom>100</w:Zoom></w:WordDocument></xml>
  <![endif]-->
  <style>
    @page { margin: 2cm 2.2cm; }
    body {
      font-family: Arial, Helvetica, sans-serif;
      font-size: 9.5pt;
      color: #1a1a2e;
      line-height: 1.45;
    }
    p { margin: 0; padding: 0; }
  </style>
</head>
<body>
${body.join('\n')}
</body>
</html>`;
  }

  // ── Side-by-side highlighted tailored renderer ───────────────────────────

  private buildHighlightedTailoredHtml(original: string, tailored: string): SafeHtml {
    const origLines = original.split('\n');
    const tailLines = tailored.split('\n');

    // LCS line diff
    const m = origLines.length, n = tailLines.length;
    const dp: number[][] = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 1; i <= m; i++)
      for (let j = 1; j <= n; j++)
        dp[i][j] = origLines[i-1].trim() === tailLines[j-1].trim()
          ? dp[i-1][j-1] + 1 : Math.max(dp[i-1][j], dp[i][j-1]);

    type RawOp = { type: 'same' | 'add' | 'remove'; text: string };
    const ops: RawOp[] = [];
    let ii = m, jj = n;
    while (ii > 0 || jj > 0) {
      if (ii > 0 && jj > 0 && origLines[ii-1].trim() === tailLines[jj-1].trim()) {
        ops.unshift({ type: 'same', text: tailLines[jj-1] }); ii--; jj--;
      } else if (jj > 0 && (ii === 0 || dp[ii][jj-1] >= dp[ii-1][jj])) {
        ops.unshift({ type: 'add', text: tailLines[jj-1] }); jj--;
      } else {
        ops.unshift({ type: 'remove', text: origLines[ii-1] }); ii--;
      }
    }

    // Pair consecutive remove+add as 'change'; skip pure removes
    type PairedOp = { type: 'same' | 'add'; text: string } | { type: 'change'; text: string; orig: string };
    const paired: PairedOp[] = [];
    for (let k = 0; k < ops.length; k++) {
      if (ops[k].type === 'remove' && k + 1 < ops.length && ops[k + 1].type === 'add') {
        paired.push({ type: 'change', text: ops[k + 1].text, orig: ops[k].text });
        k++;
      } else if (ops[k].type !== 'remove') {
        paired.push(ops[k] as PairedOp);
      }
    }

    // Render: same logic as formatResumeHtml but with highlight wrappers
    const sectionKeywords = [
      'summary', 'objective', 'profile', 'experience', 'work experience',
      'employment', 'education', 'skills', 'technical skills', 'certifications',
      'projects', 'achievements', 'awards', 'languages', 'interests',
      'professional experience', 'qualifications', 'personal profile',
      'declaration', 'educational qualification'
    ];
    const actionVerbs = /^(designed|developed|implemented|built|led|architected|delivered|created|established|managed|maintained|optimised|optimized|integrated|deployed|migrated|configured|automated|improved|reduced|increased|streamlined|refactored|resolved|analysed|analyzed|collaborated|coordinated|mentored|reviewed|introduced|enabled|supported|ensured|defined|extended|modelled|modeled|contributed|enhanced|provided|handled|worked|wrote|tested|documented|upgraded|monitored|produced|drove|facilitated|standardised|standardized)\b/i;

    const html: string[] = [];
    let inResp = false;

    for (let k = 0; k < paired.length; k++) {
      const op = paired[k];
      const trimmed = op.text.trim();

      // Determine text escaper: for changed lines use word-level highlight
      const esc = (s: string) =>
        op.type === 'change' ? this.highlightNewWords((op as { orig: string }).orig, s) : this.escapeHtml(s);

      // Wrapper spans for line-level coloring
      const ws = op.type === 'add'    ? '<span class="hl-line-add">'
               : op.type === 'change' ? '<span class="hl-line-change">'
               : '';
      const we = op.type !== 'same' ? '</span>' : '';

      if (!trimmed) { html.push('<div style="height:0.4rem"></div>'); continue; }

      if (/^RESPONSIBILITIES[-–]?\s*$/i.test(trimmed)) {
        html.push(`${ws}<div class="resp-heading">${this.escapeHtml(trimmed.replace(/[-–]+$/, '').trim())}</div>${we}`);
        inResp = true; continue;
      }

      const lower = trimmed.toLowerCase().replace(/:$/, '');
      const isAllCaps = trimmed === trimmed.toUpperCase() && trimmed.length > 3 && /[A-Z]/.test(trimmed);
      if (isAllCaps || sectionKeywords.includes(lower)) {
        inResp = false;
        html.push(`${ws}<div class="section-heading">${this.escapeHtml(trimmed.replace(/:$/, ''))}</div>${we}`);
        continue;
      }

      const labelMatch = trimmed.match(/^(Project\s*#?\d*|Project\s+Title|Project\s+Outline|Project\s+Description|Role|Company|Client|Technologies|Team\s+Size)\s*:/i);
      if (labelMatch) {
        inResp = false;
        const rest = trimmed.slice(labelMatch[0].length).trim();
        html.push(
          `${ws}<div class="proj-label"><span class="proj-label__key">${this.escapeHtml(labelMatch[0])}</span>` +
          (rest ? ` <span class="proj-label__val">${esc(rest)}</span>` : '') +
          `</div>${we}`
        );
        continue;
      }

      const bulletMatch = trimmed.match(/^[Ø•\-\*\u25a0\u2022\u25c6◆](.+)/) || trimmed.match(/^\d+\.\s+(.+)/);
      if (bulletMatch) {
        const content = bulletMatch[1]?.trim() || trimmed.slice(1).trim();
        html.push(`${ws}<div class="resume-bullet">${esc(content)}</div>${we}`);
        continue;
      }

      if (inResp && actionVerbs.test(trimmed)) {
        html.push(`${ws}<div class="resume-bullet">${esc(trimmed)}</div>${we}`);
        continue;
      }

      const wc = trimmed.split(/\s+/).length;
      if (wc <= 8 && /[A-Z]/.test(trimmed[0]) && !trimmed.endsWith('.') && k < paired.length - 1) {
        const nextText = paired[k + 1]?.text.trim() ?? '';
        if (/\d{4}|present|current|till date|pvt|ltd|inc|llc/i.test(trimmed + nextText)) {
          html.push(`${ws}<div class="job-title">${esc(trimmed)}</div>${we}`);
          continue;
        }
      }

      if (/\d{4}|jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec/i.test(trimmed) && wc <= 10) {
        html.push(`${ws}<div class="job-meta">${esc(trimmed)}</div>${we}`);
        continue;
      }

      html.push(`${ws}<div class="resume-para">${esc(trimmed)}</div>${we}`);
    }

    return this.sanitizer.bypassSecurityTrustHtml(html.join(''));
  }

  private highlightNewWords(origLine: string, newText: string): string {
    const origWords = new Set(origLine.toLowerCase().split(/\W+/).filter(w => w.length > 1));
    const tokens = newText.match(/\w+|\W+/g) ?? [newText];
    return tokens.map(token => {
      if (/^\W+$/.test(token)) return this.escapeHtml(token);
      const escaped = this.escapeHtml(token);
      return origWords.has(token.toLowerCase()) ? escaped : `<mark class="hl-word">${escaped}</mark>`;
    }).join('');
  }

  private escapeHtml(s: string): string {
    return s
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }
}

// Normalises raw text extracted from a Word .docx file so the backend pipeline
// sees clean ASCII-like text instead of Word-specific Unicode artefacts.
// PDF text from pdfjs arrives as a flat stream with words run together across columns.
// This normalizer re-inserts spaces, fixes common ligature artefacts, and cleans up
// the same Unicode noise as the DOCX normalizer.
function normalizePdfText(raw: string): string {
  return raw
    // Re-insert space before capital letters jammed together (e.g. "JavaDeveloper" → "Java Developer")
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    // Common ligature artefacts from PDF font encoding
    .replace(/ﬁ/g, 'fi').replace(/ﬂ/g, 'fl').replace(/ﬀ/g, 'ff')
    .replace(/ﬃ/g, 'ffi').replace(/ﬄ/g, 'ffl').replace(/ﬅ/g, 'ft')
    // Then apply all the same Unicode normalisation as DOCX
    .replace(/[\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u202F\u205F]/g, ' ')
    .replace(/[\u200B\u200C\u200D\uFEFF]/g, '')
    .replace(/[\u2018\u2019]/g, "'")
    .replace(/[\u201C\u201D]/g, '"')
    .replace(/[\u2013\u2014\u2015]/g, '-')
    .replace(/[\u2022\u2023\u25AA\u25CF\u25E6\u2043\u204C\u204D\u2219]/g, '•')
    .replace(/\r\n/g, '\n').replace(/\r/g, '\n')
    .replace(/[ \t]{2,}/g, ' ')
    // Collapse 3+ blank lines down to 2 (PDF pages leave big gaps)
    .replace(/\n{3,}/g, '\n\n')
    .split('\n').map((l: string) => l.trimEnd()).join('\n')
    .trim();
}

function normalizeDocxText(raw: string): string {
  return raw
    // Non-breaking and other invisible spaces → regular space
    .replace(/[\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u202F\u205F]/g, ' ')
    // Zero-width characters → remove
    .replace(/[\u200B\u200C\u200D\uFEFF]/g, '')
    // Smart / curly quotes → straight quotes
    .replace(/[\u2018\u2019]/g, "'")
    .replace(/[\u201C\u201D]/g, '"')
    // Em dash, en dash, horizontal bar → hyphen
    .replace(/[\u2013\u2014\u2015]/g, '-')
    // Unicode bullet variants → standard bullet
    .replace(/[\u2022\u2023\u25AA\u25CF\u25E6\u2043\u204C\u204D\u2219]/g, '•')
    // Windows line endings → Unix
    .replace(/\r\n/g, '\n')
    .replace(/\r/g, '\n')
    // Collapse runs of spaces on a single line (but preserve indentation intent)
    .replace(/[ \t]{2,}/g, ' ')
    // Trim trailing whitespace from each line
    .split('\n').map(l => l.trimEnd()).join('\n')
    .trim();
}
