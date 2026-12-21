import { Component, inject, signal } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <div class="login-page">
      <div class="login-card">
        <div class="brand">
          <span class="brand-icon">🤖</span>
          <h1>Job Automation</h1>
        </div>
        <p class="tagline">Sign in to your account</p>

        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div class="field">
            <label for="email">Email</label>
            <input id="email" type="email" formControlName="email"
                   autocomplete="email" placeholder="you@example.com" />
          </div>
          <div class="field">
            <label for="password">Password</label>
            <input id="password" type="password" formControlName="password"
                   autocomplete="current-password" placeholder="••••••••" />
          </div>

          @if (errorMessage()) {
            <div class="alert">{{ errorMessage() }}</div>
          }

          <button type="submit" [disabled]="form.invalid || loading()">
            @if (loading()) { <span class="spinner"></span> Signing in... }
            @else { Sign in }
          </button>
        </form>

        <p class="register-link">
          Don't have an account?
          <a routerLink="/auth/register">Create one</a>
        </p>
      </div>
    </div>
  `,
  styles: [`
    .login-page { display: flex; align-items: center; justify-content: center; min-height: 100vh; background: #f0f2f5; }
    .login-card { background: #fff; padding: 2.5rem; border-radius: 12px; box-shadow: 0 4px 24px rgba(0,0,0,0.1); width: 100%; max-width: 400px; }

    .brand { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 0.25rem; }
    .brand-icon { font-size: 1.6rem; }
    h1 { margin: 0; font-size: 1.4rem; color: #1e1e2e; }
    .tagline { margin: 0 0 1.75rem; color: #888; font-size: 0.9rem; }

    .field { display: flex; flex-direction: column; gap: 0.4rem; margin-bottom: 1rem; }
    label { font-size: 0.8rem; font-weight: 600; color: #444; text-transform: uppercase; letter-spacing: 0.04em; }
    input { padding: 0.65rem 0.85rem; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.95rem; transition: border-color 0.15s; }
    input:focus { outline: none; border-color: #6366f1; box-shadow: 0 0 0 3px rgba(99,102,241,0.12); }

    .alert { background: #fef2f2; border: 1px solid #fecaca; color: #dc2626; border-radius: 7px; padding: 0.65rem 0.85rem; font-size: 0.875rem; margin-bottom: 0.75rem; }

    button { width: 100%; padding: 0.75rem; background: #6366f1; color: #fff; border: none; border-radius: 7px; font-size: 0.95rem; font-weight: 600; cursor: pointer; margin-top: 0.5rem; display: flex; align-items: center; justify-content: center; gap: 0.5rem; transition: background 0.15s; }
    button:hover:not(:disabled) { background: #4f46e5; }
    button:disabled { opacity: 0.6; cursor: not-allowed; }

    .spinner { width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.4); border-top-color: #fff; border-radius: 50%; animation: spin 0.7s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }

    .register-link { text-align: center; margin: 1.25rem 0 0; font-size: 0.875rem; color: #888; }
    .register-link a { color: #6366f1; text-decoration: none; font-weight: 600; }
    .register-link a:hover { text-decoration: underline; }
  `],
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly errorMessage = signal('');

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
  });

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { email, password } = this.form.getRawValue();

    this.authService.login({ email: email!, password: password! }).subscribe({
      next: (response) => {
        const destination = response.user?.hasLinkedInSetup === false ? '/settings' : '/dashboard';
        this.router.navigate([destination]);
      },
      error: (err: HttpErrorResponse) => {
        if (err.status === 0) {
          this.errorMessage.set('Cannot reach the server. Make sure the API is running.');
        } else if (err.status === 401) {
          this.errorMessage.set('Invalid email or password.');
        } else {
          this.errorMessage.set('Something went wrong. Please try again.');
        }
        this.loading.set(false);
      },
    });
  }
}
