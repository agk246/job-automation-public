import { Component, inject, signal } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ApiService } from '../../../core/services/api.service';
import { RegisterRequest } from '../../../core/models/user.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <div class="register-page">
      <div class="register-card">
        <div class="brand">
          <span class="brand-icon">🤖</span>
          <h1>Job Automation</h1>
        </div>
        <p class="tagline">Create your account</p>

        <form [formGroup]="form" (ngSubmit)="onSubmit()">
          <div class="field-row">
            <div class="field">
              <label>First Name</label>
              <input formControlName="firstName" placeholder="John" />
              @if (form.get('firstName')?.invalid && form.get('firstName')?.dirty) {
                <span class="field-error">Required.</span>
              }
            </div>
            <div class="field">
              <label>Last Name</label>
              <input formControlName="lastName" placeholder="Doe" />
              @if (form.get('lastName')?.invalid && form.get('lastName')?.dirty) {
                <span class="field-error">Required.</span>
              }
            </div>
          </div>

          <div class="field">
            <label>Email</label>
            <input type="email" formControlName="email" placeholder="you@example.com" autocomplete="email" />
            @if (form.get('email')?.invalid && form.get('email')?.dirty) {
              <span class="field-error">Enter a valid email address.</span>
            }
          </div>

          <div class="field">
            <label>Password</label>
            <input type="password" formControlName="password" placeholder="Min. 6 characters" autocomplete="new-password" />
            @if (form.get('password')?.hasError('minlength') && form.get('password')?.dirty) {
              <span class="field-error">Password must be at least 6 characters.</span>
            }
          </div>

          <div class="field">
            <label>Confirm Password</label>
            <input type="password" formControlName="confirmPassword" placeholder="Re-enter password" autocomplete="new-password" />
            @if (form.hasError('passwordMismatch') && form.get('confirmPassword')?.dirty) {
              <span class="field-error">Passwords do not match.</span>
            }
          </div>

          @if (errorMessage()) {
            <div class="alert alert--error">{{ errorMessage() }}</div>
          }
          @if (success()) {
            <div class="alert alert--success">Account created! Redirecting to login...</div>
          }

          <button type="submit" [disabled]="form.invalid || loading()">
            @if (loading()) { <span class="spinner"></span> Creating account... }
            @else { Create account }
          </button>
        </form>

        <p class="login-link">
          Already have an account?
          <a routerLink="/auth/login">Sign in</a>
        </p>
      </div>
    </div>
  `,
  styles: [`
    .register-page { display: flex; align-items: center; justify-content: center; min-height: 100vh; background: #f0f2f5; }
    .register-card { background: #fff; padding: 2.5rem; border-radius: 12px; box-shadow: 0 4px 24px rgba(0,0,0,0.1); width: 100%; max-width: 440px; }

    .brand { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 0.25rem; }
    .brand-icon { font-size: 1.6rem; }
    h1 { margin: 0; font-size: 1.4rem; color: #1e1e2e; }
    .tagline { margin: 0 0 1.75rem; color: #888; font-size: 0.9rem; }

    .field-row { display: grid; grid-template-columns: 1fr 1fr; gap: 0.75rem; }
    .field { display: flex; flex-direction: column; gap: 0.4rem; margin-bottom: 1rem; }
    label { font-size: 0.8rem; font-weight: 600; color: #444; text-transform: uppercase; letter-spacing: 0.04em; }
    input { padding: 0.65rem 0.85rem; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.95rem; }
    input:focus { outline: none; border-color: #6366f1; box-shadow: 0 0 0 3px rgba(99,102,241,0.12); }
    .field-error { font-size: 0.8rem; color: #dc2626; }

    .alert { border-radius: 7px; padding: 0.65rem 0.85rem; font-size: 0.875rem; margin-bottom: 0.75rem; }
    .alert--error { background: #fef2f2; border: 1px solid #fecaca; color: #dc2626; }
    .alert--success { background: #f0fdf4; border: 1px solid #bbf7d0; color: #166534; }

    button { width: 100%; padding: 0.75rem; background: #6366f1; color: #fff; border: none; border-radius: 7px; font-size: 0.95rem; font-weight: 600; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 0.5rem; }
    button:hover:not(:disabled) { background: #4f46e5; }
    button:disabled { opacity: 0.6; cursor: not-allowed; }

    .spinner { width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.4); border-top-color: #fff; border-radius: 50%; animation: spin 0.7s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }

    .login-link { text-align: center; margin: 1.25rem 0 0; font-size: 0.875rem; color: #888; }
    .login-link a { color: #6366f1; text-decoration: none; font-weight: 600; }
  `],
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly success = signal(false);

  readonly form = this.fb.group({
    firstName:       ['', [Validators.required, Validators.minLength(1)]],
    lastName:        ['', [Validators.required, Validators.minLength(1)]],
    email:           ['', [Validators.required, Validators.email]],
    password:        ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', Validators.required],
  }, { validators: passwordMatchValidator });

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { email, password, firstName, lastName } = this.form.getRawValue();
    const req: RegisterRequest = { email: email!, password: password!, firstName: firstName!, lastName: lastName! };

    this.api.post<{ message: string }>('auth/register', req).subscribe({
      next: () => {
        this.success.set(true);
        setTimeout(() => this.router.navigate(['/auth/login']), 1000);
      },
      error: (err: HttpErrorResponse) => {
        if (err.status === 0) {
          this.errorMessage.set('Cannot reach the server. Make sure the API is running.');
        } else if (err.status === 400) {
          const errors = err.error as Array<{ description: string }>;
          this.errorMessage.set(errors?.[0]?.description ?? 'Registration failed. Check your details.');
        } else {
          this.errorMessage.set('Something went wrong. Please try again.');
        }
        this.loading.set(false);
      },
    });
  }
}

function passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
  const pw  = control.get('password')?.value;
  const cpw = control.get('confirmPassword')?.value;
  return pw && cpw && pw !== cpw ? { passwordMismatch: true } : null;
}
