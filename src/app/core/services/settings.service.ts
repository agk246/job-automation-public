import { Injectable, inject } from '@angular/core';
import { ApiService } from './api.service';
import {
  SettingsData, UserProfile, SearchPreferences,
  LinkedInLoginRequest, LinkedInLoginResponse,
  CookieValidateResponse, PlatformCredentials, SkillProfile,
} from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class SettingsService {
  private readonly api = inject(ApiService);

  // GET /api/settings
  getSettings() {
    return this.api.get<SettingsData>('settings');
  }

  // PUT /api/settings  — saves profile + optional cookie
  saveSettings(profile: UserProfile, cookieValue?: string) {
    return this.api.put<{ message: string }>('settings', { profile, cookieValue });
  }

  // PUT /api/settings  — saves search preferences only
  saveSearchPreferences(searchPreferences: SearchPreferences) {
    return this.api.put<{ message: string }>('settings', { searchPreferences });
  }

  // POST /api/auth/login  — Playwright logs into LinkedIn
  loginWithCredentials(req: LinkedInLoginRequest) {
    return this.api.post<LinkedInLoginResponse>('auth/linkedin-login', req);
  }

  // POST /api/auth/validate-cookie
  validateCookie(cookie: string) {
    return this.api.post<CookieValidateResponse>('auth/validate-cookie', { cookie });
  }

  // DELETE /api/auth/linkedin-session — clears saved session so a different account can log in
  clearLinkedInSession() {
    return this.api.delete<{ message: string }>('auth/linkedin-session');
  }

  // PUT /api/settings — saves job platform credentials
  savePlatformCredentials(platforms: PlatformCredentials) {
    return this.api.put<{ message: string }>('settings', { platforms });
  }

  // PUT /api/settings — saves resume skill profile
  saveSkillProfile(skillProfile: SkillProfile) {
    return this.api.put<{ message: string }>('settings', { skillProfile });
  }
}
