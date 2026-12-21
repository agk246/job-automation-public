import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ApplicationService } from '../../core/services/application.service';
import { Application } from '../../core/models/application.model';
import { ApplicationStats } from '../../core/models/application.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, DatePipe],
  template: `
    <div class="dashboard">
      <div class="page-header">
        <h1>Dashboard</h1>
        <p class="subtitle">Your LinkedIn automation at a glance.</p>
      </div>

      <!-- ── Stat cards ──────────────────────────────────────────────────── -->
      @if (statsLoading()) {
        <div class="stats-grid">
          @for (i of [1,2,3,4,5]; track i) {
            <div class="stat-skeleton"></div>
          }
        </div>
      } @else {
        <div class="stats-grid">
          <div class="stat-card stat-card--primary" routerLink="/applications">
            <div class="stat-card__icon">📋</div>
            <div class="stat-card__value">{{ stats()?.total ?? 0 }}</div>
            <div class="stat-card__label">Total</div>
          </div>
          <div class="stat-card stat-card--applied" routerLink="/applications">
            <div class="stat-card__icon">✅</div>
            <div class="stat-card__value">{{ stats()?.applied ?? 0 }}</div>
            <div class="stat-card__label">Applied</div>
          </div>
          <div class="stat-card stat-card--today">
            <div class="stat-card__icon">🚀</div>
            <div class="stat-card__value">{{ stats()?.appliedToday ?? 0 }}</div>
            <div class="stat-card__label">Applied Today</div>
          </div>
          <div class="stat-card stat-card--skipped" routerLink="/applications">
            <div class="stat-card__icon">⏭</div>
            <div class="stat-card__value">{{ stats()?.skipped ?? 0 }}</div>
            <div class="stat-card__label">Skipped</div>
          </div>
          <div class="stat-card stat-card--error" routerLink="/applications">
            <div class="stat-card__icon">❌</div>
            <div class="stat-card__value">{{ stats()?.errors ?? 0 }}</div>
            <div class="stat-card__label">Errors</div>
          </div>
        </div>
      }

      <!-- ── Quick Actions ─────────────────────────────────────────────── -->
      <div class="quick-actions">
        <a routerLink="/job-search" class="action-btn action-btn--primary">
          🔍 Find Jobs
        </a>
        <a routerLink="/applications" class="action-btn">
          📄 View Applications
        </a>
        <a routerLink="/settings" class="action-btn">
          ⚙️ Settings
        </a>
      </div>

      <!-- ── Recent Applications ───────────────────────────────────────── -->
      <div class="section-header">
        <h2>Recent Applications</h2>
        <a routerLink="/applications" class="view-all">View all →</a>
      </div>

      @if (recentLoading()) {
        <div class="recent-card">
          @for (i of [1,2,3,4,5]; track i) {
            <div class="row-skeleton"></div>
          }
        </div>
      } @else if (recent().length === 0) {
        <div class="empty-card">
          <div class="empty-icon">📭</div>
          <p>No applications yet.</p>
          <a routerLink="/job-search" class="btn-start">Start searching jobs →</a>
        </div>
      } @else {
        <div class="recent-card">
          @for (app of recent(); track app.id) {
            <div class="recent-row">
              <div class="recent-info">
                <span class="recent-role">{{ app.title }}</span>
                <span class="recent-company">{{ app.company }}</span>
              </div>
              <div class="recent-right">
                <span [class]="'badge badge--' + app.status">{{ app.status }}</span>
                <span class="recent-date">{{ app.applied_at ? (app.applied_at | date:'MMM d') : '—' }}</span>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .dashboard { max-width: 960px; }
    .page-header { margin-bottom: 1.5rem; }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #1e1e2e; }
    .subtitle { margin: 0; color: #888; font-size: 0.875rem; }

    /* ── Stat cards ── */
    .stats-grid { display: grid; grid-template-columns: repeat(5, 1fr); gap: 0.875rem; margin-bottom: 1.25rem; }
    @media (max-width: 700px) { .stats-grid { grid-template-columns: repeat(2, 1fr); } }

    .stat-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.25rem 1rem; display: flex; flex-direction: column; align-items: center; gap: 0.25rem; cursor: pointer; transition: transform 0.15s, box-shadow 0.15s; border-top: 3px solid #e5e7eb; }
    .stat-card:hover { transform: translateY(-2px); box-shadow: 0 4px 16px rgba(0,0,0,0.1); }
    .stat-card--primary { border-top-color: #6366f1; }
    .stat-card--applied  { border-top-color: #059669; }
    .stat-card--today    { border-top-color: #3b82f6; cursor: default; }
    .stat-card--skipped  { border-top-color: #d97706; }
    .stat-card--error    { border-top-color: #dc2626; }

    .stat-card__icon  { font-size: 1.3rem; }
    .stat-card__value { font-size: 2rem; font-weight: 800; color: #1e1e2e; line-height: 1; }
    .stat-card--primary .stat-card__value { color: #6366f1; }
    .stat-card--applied .stat-card__value  { color: #059669; }
    .stat-card--today .stat-card__value    { color: #3b82f6; }
    .stat-card--skipped .stat-card__value  { color: #d97706; }
    .stat-card--error .stat-card__value    { color: #dc2626; }
    .stat-card__label { font-size: 0.72rem; font-weight: 600; color: #aaa; text-transform: uppercase; letter-spacing: 0.05em; }

    .stat-skeleton { height: 108px; background: linear-gradient(90deg, #f0f0f0 25%, #e8e8e8 50%, #f0f0f0 75%); background-size: 200% 100%; animation: shimmer 1.2s infinite; border-radius: 12px; }
    @keyframes shimmer { 0% { background-position: 200% 0; } 100% { background-position: -200% 0; } }

    /* ── Quick actions ── */
    .quick-actions { display: flex; gap: 0.75rem; margin-bottom: 1.75rem; flex-wrap: wrap; }
    .action-btn { padding: 0.6rem 1.2rem; border-radius: 8px; font-size: 0.875rem; font-weight: 600; text-decoration: none; background: #fff; border: 1px solid #e5e7eb; color: #444; transition: border-color 0.15s, color 0.15s; display: flex; align-items: center; gap: 0.4rem; }
    .action-btn:hover { border-color: #6366f1; color: #6366f1; }
    .action-btn--primary { background: #6366f1; color: #fff; border-color: #6366f1; }
    .action-btn--primary:hover { background: #4f46e5; border-color: #4f46e5; color: #fff; }

    /* ── Recent section ── */
    .section-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.75rem; }
    h2 { margin: 0; font-size: 1rem; font-weight: 700; color: #1e1e2e; }
    .view-all { font-size: 0.85rem; color: #6366f1; text-decoration: none; }
    .view-all:hover { text-decoration: underline; }

    .recent-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); overflow: hidden; }
    .recent-row { display: flex; justify-content: space-between; align-items: center; padding: 0.85rem 1.25rem; border-bottom: 1px solid #f3f4f6; }
    .recent-row:last-child { border-bottom: none; }
    .recent-info { display: flex; flex-direction: column; gap: 0.15rem; }
    .recent-role { font-size: 0.9rem; font-weight: 600; color: #1e1e2e; }
    .recent-company { font-size: 0.8rem; color: #888; }
    .recent-right { display: flex; align-items: center; gap: 0.75rem; }
    .recent-date { font-size: 0.78rem; color: #bbb; }

    .row-skeleton { height: 52px; background: linear-gradient(90deg, #f0f0f0 25%, #e8e8e8 50%, #f0f0f0 75%); background-size: 200% 100%; animation: shimmer 1.2s infinite; margin: 0.5rem 1rem; border-radius: 6px; }

    .badge { padding: 0.2rem 0.6rem; border-radius: 99px; font-size: 0.72rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.04em; display: inline-block; }
    .badge--applied { background: #d1fae5; color: #065f46; }
    .badge--skipped { background: #fef3c7; color: #92400e; }
    .badge--error   { background: #fee2e2; color: #991b1b; }

    .empty-card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 3rem; text-align: center; display: flex; flex-direction: column; align-items: center; gap: 0.75rem; }
    .empty-icon { font-size: 2.5rem; }
    .empty-card p { margin: 0; color: #888; font-size: 0.9rem; }
    .btn-start { padding: 0.55rem 1.25rem; background: #6366f1; color: #fff; border-radius: 7px; text-decoration: none; font-size: 0.875rem; font-weight: 600; }
    .btn-start:hover { background: #4f46e5; }
  `],
})
export class DashboardComponent implements OnInit {
  private readonly appService = inject(ApplicationService);

  readonly stats        = signal<ApplicationStats | null>(null);
  readonly recent       = signal<Application[]>([]);
  readonly statsLoading  = signal(true);
  readonly recentLoading = signal(true);

  ngOnInit(): void {
    this.appService.getStats().subscribe({
      next: (s) => { this.stats.set(s); this.statsLoading.set(false); },
      error: ()  => this.statsLoading.set(false),
    });

    this.appService.getAll().subscribe({
      next: (apps) => {
        // most recent 5
        this.recent.set([...apps].sort((a, b) => {
          const da = a.applied_at ? new Date(a.applied_at).getTime() : 0;
          const db = b.applied_at ? new Date(b.applied_at).getTime() : 0;
          return db - da;
        }).slice(0, 5));
        this.recentLoading.set(false);
      },
      error: () => this.recentLoading.set(false),
    });
  }
}
