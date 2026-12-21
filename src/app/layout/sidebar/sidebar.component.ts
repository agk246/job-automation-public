import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavItem {
  label: string;
  route: string;
  icon: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="sidebar">
      <ul class="sidebar__nav">
        @for (item of navItems; track item.route) {
          <li>
            <a
              [routerLink]="item.route"
              routerLinkActive="sidebar__link--active"
              class="sidebar__link"
            >
              <span class="sidebar__icon">{{ item.icon }}</span>
              <span>{{ item.label }}</span>
            </a>
          </li>
        }
      </ul>
    </nav>
  `,
  styles: [`
    .sidebar {
      width: 220px;
      min-height: 100%;
      background: #2a2a3e;
      padding: 1rem 0;
    }
    .sidebar__nav { list-style: none; margin: 0; padding: 0; }
    .sidebar__link {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.75rem 1.25rem;
      color: #ccc;
      text-decoration: none;
      transition: background 0.15s;
    }
    .sidebar__link:hover { background: rgba(255,255,255,0.05); color: #fff; }
    .sidebar__link--active { background: rgba(255,255,255,0.1); color: #fff; font-weight: 600; }
  `],
})
export class SidebarComponent {
  readonly navItems: NavItem[] = [
    { label: 'Dashboard',    route: '/dashboard',    icon: '📊' },
    { label: 'Job Search',   route: '/job-search',   icon: '🔍' },
    { label: 'Applications', route: '/applications', icon: '📋' },
    { label: 'Resume',         route: '/resume',               icon: '📄' },
    { label: 'Market Skills',  route: '/resume/market-skills', icon: '📈' },
    { label: 'Settings',       route: '/settings',             icon: '⚙️' },
  ];
}
