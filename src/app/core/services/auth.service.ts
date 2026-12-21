import { Injectable, inject, signal, computed, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { ApiService } from './api.service';
import { LoginRequest, LoginResponse, User } from '../models/user.model';

const TOKEN_KEY = 'access_token';
const REFRESH_TOKEN_KEY = 'refresh_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  private readonly _currentUser = signal<User | null>(null);

  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);
  readonly hasLinkedInSetup = computed(() => this._currentUser()?.hasLinkedInSetup === true);

  login(request: LoginRequest) {
    return this.api.post<LoginResponse>('auth/login', request).pipe(
      tap((response) => {
        if (this.isBrowser) {
          localStorage.setItem(TOKEN_KEY, response.accessToken);
          localStorage.setItem(REFRESH_TOKEN_KEY, response.refreshToken);
        }
        this._currentUser.set(response.user);
      }),
    );
  }

  /** Call after a successful LinkedIn setup in settings to update the signal without a round-trip. */
  markLinkedInSetup(): void {
    const user = this._currentUser();
    if (user) this._currentUser.set({ ...user, hasLinkedInSetup: true });
  }

  logout(): void {
    this.clearToken();
    this.router.navigate(['/auth/login']);
  }

  getToken(): string | null {
    return this.isBrowser ? localStorage.getItem(TOKEN_KEY) : null;
  }

  clearToken(): void {
    if (this.isBrowser) {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(REFRESH_TOKEN_KEY);
    }
    this._currentUser.set(null);
  }

  loadCurrentUser() {
    return this.api.get<User>('auth/me').pipe(
      tap((user) => this._currentUser.set(user)),
    );
  }
}
