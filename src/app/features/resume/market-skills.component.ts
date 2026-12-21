import { Component, inject, signal, computed, OnInit } from '@angular/core';
import { ResumeService } from '../../core/services/resume.service';
import { SkillCategoryGroup, SkillSummary, SkillCategory } from '../../core/models/resume.model';

const DOMAIN_OPTIONS = ['All', 'Backend', 'Frontend', 'DataAnalyst', 'DevOps'] as const;
type DomainOption = (typeof DOMAIN_OPTIONS)[number];

// "All skills" / "New only" / "Recent only" view filters
const VIEW_OPTIONS = ['All', 'New', 'Recent', 'JD Source', 'Resume Source'] as const;
type ViewOption = (typeof VIEW_OPTIONS)[number];

const CATEGORY_ICONS: Record<string, string> = {
  Language:        '🔤',
  Framework:       '🧩',
  Database:        '🗄️',
  Cloud:           '☁️',
  DevOps:          '⚙️',
  AI:              '🤖',
  DataEngineering: '📊',
  Security:        '🔒',
  Architecture:    '🏗️',
  Messaging:       '📨',
  Testing:         '🧪',
  Tool:            '🛠️',
  Other:           '📦',
};

// NEW  = skill first inserted within this many days (createdAt)
const NEW_THRESHOLD_DAYS  = 7;
// RECENT = skill seen in latest optimization run (lastSeenAt within this many hours)
const RECENT_THRESHOLD_HOURS = 48;

@Component({
  selector: 'app-market-skills',
  standalone: true,
  template: `
    <div class="ms-page">
      <div class="ms-header">
        <div>
          <h1>Market Skills</h1>
          <p class="ms-subtitle">Skills discovered from job descriptions — ranked by demand</p>
        </div>
        <div class="ms-controls">
          <!-- Domain filter -->
          <div class="ms-filter-group">
            <span class="ms-filter-label">Domain</span>
            <div class="ms-filters">
              @for (d of domains; track d) {
                <button class="ms-domain-btn" [class.ms-domain-btn--active]="selectedDomain() === d"
                        (click)="selectDomain(d)">{{ d }}</button>
              }
            </div>
          </div>
          <!-- View filter -->
          <div class="ms-filter-group">
            <span class="ms-filter-label">Show</span>
            <div class="ms-filters">
              @for (v of views; track v) {
                <button class="ms-view-btn" [class.ms-view-btn--active]="selectedView() === v"
                        (click)="selectView(v)">{{ v }}</button>
              }
            </div>
          </div>
          <button class="ms-refresh-btn" (click)="load()" title="Refresh">↻</button>
        </div>
      </div>

      @if (loading()) {
        <div class="ms-loading">
          @for (i of [1,2,3,4]; track i) { <div class="ms-skeleton"></div> }
        </div>
      } @else if (error()) {
        <div class="ms-error">Failed to load market skills. {{ error() }}</div>
      } @else if (filteredGroups().length === 0) {
        <div class="ms-empty">
          <p>No skills match the current filter.</p>
          <p class="ms-empty-hint">Try a different view or run a resume optimization first.</p>
        </div>
      } @else {

        <!-- Summary bar -->
        <div class="ms-summary">
          <span class="ms-stat"><strong>{{ totalSkills() }}</strong> total</span>
          <span class="ms-stat">
            <span class="ms-dot ms-dot--new"></span>
            <strong>{{ newCount() }}</strong> new this week
          </span>
          <span class="ms-stat">
            <span class="ms-dot ms-dot--recent"></span>
            <strong>{{ recentCount() }}</strong> seen in last 48h
          </span>
          <span class="ms-stat">
            <span class="ms-dot ms-dot--ai"></span>
            <strong>{{ aiVerifiedCount() }}</strong> AI-classified
          </span>
          <span class="ms-stat">top: <strong>{{ topSkill() }}</strong></span>
        </div>

        <!-- Differentiation legend -->
        <div class="ms-legend-box">
          <div class="ms-legend-title">How to read the badges</div>
          <div class="ms-legend-items">
            <span class="ms-badge ms-badge--new">NEW</span>
            <span class="ms-legend-desc">Brand-new skill discovered in the last 7 days (first time ever seen)</span>
            <span class="ms-badge ms-badge--recent">RECENT</span>
            <span class="ms-legend-desc">Existing skill seen again in the last 48 h (frequency reinforced)</span>
            <span class="ms-badge ms-badge--ai">AI</span>
            <span class="ms-legend-desc">Category verified by AI classifier</span>
            <span class="ms-badge ms-badge--jd">JD</span>
            <span class="ms-legend-desc">Sourced from a job description</span>
            <span class="ms-badge ms-badge--resume">CV</span>
            <span class="ms-legend-desc">Sourced from your resume</span>
            <span class="ms-badge ms-badge--gap">G#</span>
            <span class="ms-legend-desc">Number of times this was a gap in your resume</span>
            <span class="ms-badge ms-badge--match">M#</span>
            <span class="ms-legend-desc">Number of times this was a match</span>
          </div>
        </div>

        <!-- Category grid -->
        <div class="ms-grid">
          @for (group of filteredGroups(); track group.category) {
            <div class="ms-card">
              <div class="ms-card__header">
                <span class="ms-card__icon">{{ icon(group.category) }}</span>
                <span class="ms-card__title">{{ group.category }}</span>
                <span class="ms-card__count">{{ group.skills.length }}</span>
              </div>
              <ul class="ms-skill-list">
                @for (s of group.skills.slice(0, expanded().has(group.category) ? 999 : 8); track s.skill) {
                  <li class="ms-skill-item" [class.ms-skill-item--new]="isNew(s)" [class.ms-skill-item--recent]="isRecent(s) && !isNew(s)">
                    <span class="ms-skill-name">{{ s.skill }}</span>
                    <span class="ms-skill-bars">
                      <span class="ms-bar ms-bar--freq" [style.width.px]="barWidth(s.frequencyCount, maxFreq())"></span>
                    </span>
                    <span class="ms-skill-freq">{{ s.frequencyCount }}×</span>
                    @if (isNew(s)) {
                      <span class="ms-badge ms-badge--new" title="First discovered {{ daysAgo(s.createdAt) }}">NEW</span>
                    }
                    @if (isRecent(s) && !isNew(s)) {
                      <span class="ms-badge ms-badge--recent" title="Last seen {{ hoursAgo(s.lastSeenAt) }}">RECENT</span>
                    }
                    @if (s.isAiVerified) {
                      <span class="ms-badge ms-badge--ai" title="AI-verified category">AI</span>
                    }
                    @if (s.source === 'JobDescription') {
                      <span class="ms-badge ms-badge--jd" title="From job description">JD</span>
                    }
                    @if (s.source === 'Resume') {
                      <span class="ms-badge ms-badge--resume" title="From your resume">CV</span>
                    }
                    @if (s.gapCount > 0) {
                      <span class="ms-badge ms-badge--gap" title="Gap {{ s.gapCount }}×">G{{ s.gapCount }}</span>
                    }
                    @if (s.matchCount > 0) {
                      <span class="ms-badge ms-badge--match" title="Matched {{ s.matchCount }}×">M{{ s.matchCount }}</span>
                    }
                  </li>
                }
              </ul>
              @if (group.skills.length > 8) {
                <button class="ms-show-more" (click)="toggleExpand(group.category)">
                  {{ expanded().has(group.category) ? 'Show less' : 'Show ' + (group.skills.length - 8) + ' more' }}
                </button>
              }
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .ms-page { padding: 1.5rem 2rem; max-width: 1200px; }

    .ms-header {
      display: flex; align-items: flex-start; justify-content: space-between;
      flex-wrap: wrap; gap: 1rem; margin-bottom: 1.5rem;
    }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #e0e0f0; }
    .ms-subtitle { margin: 0; color: #888; font-size: 0.9rem; }

    .ms-controls { display: flex; flex-direction: column; gap: 0.5rem; align-items: flex-end; }
    .ms-filter-group { display: flex; align-items: center; gap: 0.5rem; }
    .ms-filter-label { font-size: 0.75rem; color: #666; min-width: 44px; text-align: right; }

    .ms-filters, .ms-view-btns { display: flex; gap: 0.4rem; flex-wrap: wrap; align-items: center; }
    .ms-domain-btn, .ms-view-btn {
      padding: 0.28rem 0.75rem; border-radius: 20px; border: 1px solid #444;
      background: #2a2a3e; color: #aaa; cursor: pointer; font-size: 0.78rem; transition: all 0.15s;
    }
    .ms-domain-btn:hover, .ms-view-btn:hover { border-color: #667eea; color: #fff; }
    .ms-domain-btn--active, .ms-view-btn--active { background: #667eea; border-color: #667eea; color: #fff; font-weight: 600; }
    .ms-refresh-btn {
      padding: 0.35rem 0.6rem; border-radius: 20px; border: 1px solid #444;
      background: #2a2a3e; color: #aaa; cursor: pointer; font-size: 1rem; transition: all 0.15s;
      align-self: flex-end;
    }
    .ms-refresh-btn:hover { border-color: #667eea; color: #fff; }

    /* Summary bar */
    .ms-summary {
      display: flex; gap: 1.5rem; margin-bottom: 0.75rem;
      font-size: 0.875rem; color: #aaa; flex-wrap: wrap; align-items: center;
    }
    .ms-stat strong { color: #e0e0f0; }
    .ms-dot {
      display: inline-block; width: 8px; height: 8px; border-radius: 50%;
      margin-right: 4px; vertical-align: middle;
    }
    .ms-dot--new    { background: #fbbf24; }
    .ms-dot--recent { background: #22d3ee; }
    .ms-dot--ai     { background: #818cf8; }

    /* Legend box */
    .ms-legend-box {
      background: #12121f; border: 1px solid #2d2d4e; border-radius: 8px;
      padding: 0.75rem 1rem; margin-bottom: 1.25rem;
    }
    .ms-legend-title { font-size: 0.72rem; font-weight: 700; text-transform: uppercase;
      letter-spacing: 0.07em; color: #555; margin-bottom: 0.5rem; }
    .ms-legend-items {
      display: flex; flex-wrap: wrap; gap: 0.4rem 1rem; align-items: center;
      font-size: 0.78rem; color: #666;
    }
    .ms-legend-desc { margin-right: 0.5rem; }

    /* Grid */
    .ms-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 1rem; }

    .ms-card { background: #1e1e2e; border: 1px solid #333; border-radius: 10px; padding: 1rem; }
    .ms-card__header { display: flex; align-items: center; gap: 0.5rem; margin-bottom: 0.75rem; }
    .ms-card__icon { font-size: 1.1rem; }
    .ms-card__title { font-weight: 600; color: #c0c0e0; flex: 1; }
    .ms-card__count {
      background: #2a2a3e; color: #667eea; border-radius: 10px;
      padding: 0.1rem 0.5rem; font-size: 0.75rem; font-weight: 600;
    }

    .ms-skill-list { list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 0.3rem; }
    .ms-skill-item {
      display: flex; align-items: center; gap: 0.3rem; font-size: 0.82rem;
      padding: 0.15rem 0.3rem; border-radius: 4px; transition: background 0.1s;
    }
    /* Highlight entire row for new/recent skills */
    .ms-skill-item--new    { background: rgba(251, 191, 36, 0.06); }
    .ms-skill-item--recent { background: rgba(34, 211, 238, 0.05); }

    .ms-skill-name { color: #ddd; min-width: 90px; flex-shrink: 0; }
    .ms-skill-bars { flex: 1; height: 5px; background: #2a2a3e; border-radius: 3px; overflow: hidden; }
    .ms-bar { display: block; height: 100%; border-radius: 3px; }
    .ms-bar--freq { background: linear-gradient(90deg, #667eea, #764ba2); }
    .ms-skill-freq { color: #666; font-size: 0.72rem; min-width: 24px; text-align: right; }

    /* Badges */
    .ms-badge {
      font-size: 0.58rem; font-weight: 700; padding: 0.1rem 0.25rem;
      border-radius: 3px; cursor: default; flex-shrink: 0; letter-spacing: 0.03em;
    }
    .ms-badge--new    { background: #3d2f00; color: #fbbf24; border: 1px solid #7c5f00; }
    .ms-badge--recent { background: #002d35; color: #22d3ee; border: 1px solid #006080; }
    .ms-badge--ai     { background: #1e1b4b; color: #818cf8; }
    .ms-badge--jd     { background: #1a2040; color: #60a5fa; }
    .ms-badge--resume { background: #1a301a; color: #86efac; }
    .ms-badge--gap    { background: #3d1515; color: #f87171; }
    .ms-badge--match  { background: #0f3020; color: #4ade80; }

    .ms-show-more {
      margin-top: 0.5rem; background: none; border: none; color: #667eea;
      cursor: pointer; font-size: 0.8rem; padding: 0;
    }
    .ms-show-more:hover { text-decoration: underline; }

    .ms-loading { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 1rem; }
    .ms-skeleton { height: 200px; background: #1e1e2e; border-radius: 10px; animation: pulse 1.4s ease-in-out infinite; }
    @keyframes pulse { 0%,100% { opacity:1 } 50% { opacity:0.4 } }

    .ms-error { color: #f87171; padding: 1rem; background: #1e1e2e; border-radius: 8px; }
    .ms-empty { text-align: center; padding: 3rem 1rem; color: #888; }
    .ms-empty p { margin: 0.25rem 0; }
    .ms-empty-hint { font-size: 0.85rem; color: #555; }
  `],
})
export class MarketSkillsComponent implements OnInit {
  private readonly resumeService = inject(ResumeService);

  readonly domains = DOMAIN_OPTIONS;
  readonly views   = VIEW_OPTIONS;

  readonly selectedDomain = signal<DomainOption>('All');
  readonly selectedView   = signal<ViewOption>('All');
  readonly loading  = signal(false);
  readonly error    = signal<string | null>(null);
  readonly groups   = signal<SkillCategoryGroup[]>([]);
  readonly expanded = signal<Set<string>>(new Set());

  // All skills flat list
  private readonly allSkills = computed(() => this.groups().flatMap(g => g.skills));

  readonly totalSkills    = computed(() => this.allSkills().length);
  readonly maxFreq        = computed(() => Math.max(1, ...this.allSkills().map(s => s.frequencyCount)));
  readonly topSkill       = computed(() => {
    const all = this.allSkills();
    return all.length ? all.reduce((a, b) => b.frequencyCount > a.frequencyCount ? b : a).skill : '—';
  });
  readonly newCount        = computed(() => this.allSkills().filter(s => this.isNew(s)).length);
  readonly recentCount     = computed(() => this.allSkills().filter(s => this.isRecent(s) && !this.isNew(s)).length);
  readonly aiVerifiedCount = computed(() => this.allSkills().filter(s => s.isAiVerified).length);

  // Apply the "Show" view filter on top of the loaded groups
  readonly filteredGroups = computed(() => {
    const view = this.selectedView();
    if (view === 'All') return this.groups();

    return this.groups()
      .map(g => ({
        ...g,
        skills: g.skills.filter(s => {
          if (view === 'New')           return this.isNew(s);
          if (view === 'Recent')        return this.isRecent(s) && !this.isNew(s);
          if (view === 'JD Source')     return s.source === 'JobDescription';
          if (view === 'Resume Source') return s.source === 'Resume';
          return true;
        }),
      }))
      .filter(g => g.skills.length > 0);
  });

  ngOnInit() { this.load(); }

  selectDomain(d: DomainOption) { this.selectedDomain.set(d); this.load(); }
  selectView(v: ViewOption)     { this.selectedView.set(v); }

  toggleExpand(category: string) {
    const s = new Set(this.expanded());
    s.has(category) ? s.delete(category) : s.add(category);
    this.expanded.set(s);
  }

  icon(category: string) { return CATEGORY_ICONS[category] ?? '📦'; }
  barWidth(freq: number, max: number) { return Math.round((freq / max) * 80); }

  /** True when the skill was first INSERTED within the last 7 days (genuinely new). */
  isNew(s: SkillSummary): boolean {
    if (!s.createdAt) return false;
    const days = (Date.now() - new Date(s.createdAt).getTime()) / 86_400_000;
    return days <= NEW_THRESHOLD_DAYS;
  }

  /** True when the skill was seen again within the last 48 h (frequency just bumped). */
  isRecent(s: SkillSummary): boolean {
    if (!s.lastSeenAt) return false;
    const hours = (Date.now() - new Date(s.lastSeenAt).getTime()) / 3_600_000;
    return hours <= RECENT_THRESHOLD_HOURS;
  }

  daysAgo(iso: string): string {
    const d = Math.floor((Date.now() - new Date(iso).getTime()) / 86_400_000);
    return d === 0 ? 'today' : d === 1 ? 'yesterday' : `${d} days ago`;
  }

  hoursAgo(iso: string): string {
    const h = Math.floor((Date.now() - new Date(iso).getTime()) / 3_600_000);
    return h < 1 ? 'just now' : h === 1 ? '1 h ago' : `${h} h ago`;
  }

  load() {
    this.loading.set(true);
    this.error.set(null);
    const domain = this.selectedDomain() === 'All' ? undefined : this.selectedDomain();
    this.resumeService.getMarketSkills(domain).subscribe({
      next: data => { this.groups.set(data); this.loading.set(false); },
      error: err  => { this.error.set(err?.message ?? 'Unknown error'); this.loading.set(false); },
    });
  }
}
