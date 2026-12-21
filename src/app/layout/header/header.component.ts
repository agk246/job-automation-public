import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink],
  template: `
    <header class="header">
      <div class="header__brand">
        <a routerLink="/">Job Automation</a>
      </div>
      <div class="header__actions">
        @if (authService.currentUser(); as user) {
          <span>{{ user.firstName }} {{ user.lastName }}</span>
          <button (click)="authService.logout()">Logout</button>
        }
      </div>
    </header>
  `,
  styles: [`
    .header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 0 1.5rem;
      height: 60px;
      background: #1e1e2e;
      color: #fff;
    }
    .header__brand a { color: #fff; text-decoration: none; font-weight: 600; font-size: 1.1rem; }
    .header__actions { display: flex; align-items: center; gap: 1rem; }
    button { cursor: pointer; background: transparent; border: 1px solid #fff; color: #fff; padding: 0.25rem 0.75rem; border-radius: 4px; }
  `],
})
export class HeaderComponent {
  readonly authService = inject(AuthService);
}
