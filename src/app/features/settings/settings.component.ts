import { Component, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { SettingsService } from '../../core/services/settings.service';
import { AuthService } from '../../core/services/auth.service';
import { PlatformStatus } from '../../core/models/user.model';

type LoginState = 'idle' | 'logging-in' | 'success' | 'error' | 'needs-2fa';
type SaveState  = 'idle' | 'saving' | 'saved' | 'error';
type CookieState = 'idle' | 'checking' | 'valid' | 'invalid';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule],
  template: `
    <div class="settings">

      @if (isSetupMode()) {
        <div class="setup-banner">
          <span class="setup-banner__icon">🔗</span>
          <div>
            <strong>LinkedIn connection required</strong>
            <p>Connect your LinkedIn account below to start searching and applying for jobs.</p>
          </div>
        </div>
      }

      <div class="page-header">
        <h1>Settings</h1>
        <p class="subtitle">Configure your job platform connections and profile before running automation.</p>
      </div>

      <!-- ── Card 1: Job Platforms ─────────────────────────────────────────── -->
      <div class="card">
        <h2 class="card__title">
          <span class="card__icon">🌐</span> Job Platforms
          <span class="card__hint">Connect accounts to enable automation on each platform</span>
        </h2>

        <div class="platforms-grid">

          <!-- LinkedIn -->
          <div class="platform-tile" [class.platform-tile--connected]="platforms().linkedIn">
            <div class="platform-tile__header">
              <span class="platform-logo platform-logo--linkedin">in</span>
              <div>
                <div class="platform-tile__name">LinkedIn</div>
                <div class="platform-tile__status">
                  @if (platforms().linkedIn) { <span class="status-dot status-dot--green"></span> Connected }
                  @else { <span class="status-dot status-dot--grey"></span> Not connected }
                </div>
              </div>
              @if (platforms().linkedIn) {
                <button class="btn-disconnect" (click)="disconnectLinkedIn()"
                        [disabled]="disconnectState() === 'disconnecting'">
                  @if (disconnectState() === 'disconnecting') { ... } @else { Disconnect }
                </button>
              }
            </div>

            @if (!platforms().linkedIn) {
              <!-- Login state banners -->
              @if (loginState() === 'error') {
                <div class="banner banner--error">❌ {{ loginError() }}</div>
              }
              @if (loginState() === 'needs-2fa') {
                <div class="banner banner--warn">
                  ⚠️ LinkedIn requires 2FA — complete it in the browser window, then click Try Again.
                  <button class="banner__btn" (click)="loginState.set('idle')">Try Again</button>
                </div>
              }

              <form [formGroup]="loginForm" (ngSubmit)="loginWithCredentials()" class="form platform-form">
                <div class="field">
                  <label>LinkedIn Email</label>
                  <input type="email" formControlName="email" placeholder="you@email.com" autocomplete="email" />
                </div>
                <div class="field">
                  <label>LinkedIn Password</label>
                  <div class="input-row">
                    <input [type]="showPassword() ? 'text' : 'password'"
                           formControlName="password"
                           placeholder="••••••••"
                           autocomplete="current-password" />
                    <button type="button" class="btn-toggle" (click)="showPassword.update(v => !v)">
                      {{ showPassword() ? '🙈' : '👁' }}
                    </button>
                  </div>
                </div>
                <button type="submit" class="btn-primary btn-sm"
                        [disabled]="loginForm.invalid || loginState() === 'logging-in'">
                  @if (loginState() === 'logging-in') {
                    <span class="spinner"></span> Connecting...
                  } @else {
                    Connect LinkedIn
                  }
                </button>
              </form>

              <details class="advanced">
                <summary>▾ Paste session cookie manually</summary>
                <div class="advanced__body">
                  <p class="hint">
                    Log in to LinkedIn in your browser → DevTools (F12) → Application → Cookies →
                    <code>https://www.linkedin.com</code> → copy the <code>li_at</code> value.
                  </p>
                  <div class="field">
                    <label>li_at cookie value</label>
                    <div class="input-row">
                      <input [type]="showCookie() ? 'text' : 'password'"
                             [value]="cookieValue()"
                             (input)="cookieValue.set($any($event.target).value); cookieState.set('idle')"
                             placeholder="Paste your li_at cookie here..." />
                      <button type="button" class="btn-toggle" (click)="showCookie.update(v => !v)">
                        {{ showCookie() ? '🙈' : '👁' }}
                      </button>
                    </div>
                  </div>
                  <button class="btn-outline" (click)="validateCookie()"
                          [disabled]="!cookieValue() || cookieState() === 'checking'">
                    @switch (cookieState()) {
                      @case ('checking') { <span class="spinner spinner--sm"></span> Checking... }
                      @case ('valid')    { ✅ Valid }
                      @case ('invalid')  { ❌ Invalid }
                      @default           { Validate }
                    }
                  </button>
                </div>
              </details>
            }
          </div>

          <!-- Dice -->
          <div class="platform-tile" [class.platform-tile--connected]="platforms().dice">
            <div class="platform-tile__header">
              <span class="platform-logo platform-logo--dice">D</span>
              <div>
                <div class="platform-tile__name">Dice</div>
                <div class="platform-tile__status">
                  @if (platforms().dice) { <span class="status-dot status-dot--green"></span> Connected }
                  @else { <span class="status-dot status-dot--grey"></span> Not connected }
                </div>
              </div>
              @if (platforms().dice) {
                <button class="btn-disconnect" (click)="disconnectPlatform('dice')">Disconnect</button>
              }
            </div>

            @if (!platforms().dice) {
              <div class="form platform-form">
                <p class="hint">Paste your Dice session cookie (<code>JSESSIONID</code> or auth token).</p>
                <div class="field">
                  <label>Session Cookie</label>
                  <div class="input-row">
                    <input [type]="showDiceCookie() ? 'text' : 'password'"
                           [(ngModel)]="diceCookieValue"
                           [ngModelOptions]="{standalone: true}"
                           placeholder="Paste cookie value..." />
                    <button type="button" class="btn-toggle" (click)="showDiceCookie.update(v => !v)">
                      {{ showDiceCookie() ? '🙈' : '👁' }}
                    </button>
                  </div>
                </div>
                <button class="btn-primary btn-sm"
                        [disabled]="!diceCookieValue || diceSaveState() === 'saving'"
                        (click)="saveDice()">
                  @if (diceSaveState() === 'saving') { <span class="spinner"></span> Saving... }
                  @else { Connect Dice }
                </button>
              </div>
            }
          </div>

          <!-- Naukri -->
          <div class="platform-tile" [class.platform-tile--connected]="platforms().naukri">
            <div class="platform-tile__header">
              <span class="platform-logo platform-logo--naukri">N</span>
              <div>
                <div class="platform-tile__name">Naukri</div>
                <div class="platform-tile__status">
                  @if (platforms().naukri) { <span class="status-dot status-dot--green"></span> Connected }
                  @else { <span class="status-dot status-dot--grey"></span> Not connected }
                </div>
              </div>
              @if (platforms().naukri) {
                <button class="btn-disconnect" (click)="disconnectPlatform('naukri')">Disconnect</button>
              }
            </div>

            @if (!platforms().naukri) {
              <form [formGroup]="naukriForm" (ngSubmit)="saveNaukri()" class="form platform-form">
                <div class="field">
                  <label>Naukri Email</label>
                  <input type="email" formControlName="naukriEmail" placeholder="you@email.com" />
                </div>
                <div class="field">
                  <label>Naukri Password</label>
                  <div class="input-row">
                    <input [type]="showNaukriPwd() ? 'text' : 'password'"
                           formControlName="naukriPassword"
                           placeholder="••••••••" />
                    <button type="button" class="btn-toggle" (click)="showNaukriPwd.update(v => !v)">
                      {{ showNaukriPwd() ? '🙈' : '👁' }}
                    </button>
                  </div>
                </div>
                <button type="submit" class="btn-primary btn-sm"
                        [disabled]="naukriForm.invalid || naukriSaveState() === 'saving'">
                  @if (naukriSaveState() === 'saving') { <span class="spinner"></span> Saving... }
                  @else { Connect Naukri }
                </button>
              </form>
            }
          </div>

          <!-- Indeed -->
          <div class="platform-tile" [class.platform-tile--connected]="platforms().indeed">
            <div class="platform-tile__header">
              <span class="platform-logo platform-logo--indeed">I</span>
              <div>
                <div class="platform-tile__name">Indeed</div>
                <div class="platform-tile__status">
                  @if (platforms().indeed) { <span class="status-dot status-dot--green"></span> Connected }
                  @else { <span class="status-dot status-dot--grey"></span> Not connected }
                </div>
              </div>
              @if (platforms().indeed) {
                <button class="btn-disconnect" (click)="disconnectPlatform('indeed')">Disconnect</button>
              }
            </div>

            @if (!platforms().indeed) {
              <div class="form platform-form">
                <p class="hint">Paste your Indeed session cookie (<code>CTK</code> + <code>INDEED_CSRF_TOKEN</code>).</p>
                <div class="field">
                  <label>Session Cookie</label>
                  <div class="input-row">
                    <input [type]="showIndeedCookie() ? 'text' : 'password'"
                           [(ngModel)]="indeedCookieValue"
                           [ngModelOptions]="{standalone: true}"
                           placeholder="Paste cookie value..." />
                    <button type="button" class="btn-toggle" (click)="showIndeedCookie.update(v => !v)">
                      {{ showIndeedCookie() ? '🙈' : '👁' }}
                    </button>
                  </div>
                </div>
                <button class="btn-primary btn-sm"
                        [disabled]="!indeedCookieValue || indeedSaveState() === 'saving'"
                        (click)="saveIndeed()">
                  @if (indeedSaveState() === 'saving') { <span class="spinner"></span> Saving... }
                  @else { Connect Indeed }
                </button>
              </div>
            }
          </div>

        </div><!-- /platforms-grid -->
      </div>

      <!-- ── Card 2: Your Profile ───────────────────────────────────────────── -->
      <div class="card">
        <h2 class="card__title">
          <span class="card__icon">👤</span> Your Profile
          <span class="card__hint">Used to auto-fill Easy Apply forms</span>
        </h2>

        <form [formGroup]="profileForm" (ngSubmit)="saveProfile()" class="form">
          <div class="field-row">
            <div class="field">
              <label>Full Name</label>
              <input formControlName="name" placeholder="John Doe" />
            </div>
            <div class="field">
              <label>Email</label>
              <input type="email" formControlName="email" placeholder="you@email.com" />
            </div>
          </div>

          <div class="field field--required">
            <label>Phone <span class="required-badge">Required for Easy Apply</span></label>
            <input type="tel" formControlName="phone" placeholder="+1 555 000 0000" />
            <span class="field-hint">Most Easy Apply forms require a phone number. Leave blank = job skipped.</span>
          </div>

          <div class="field-row">
            <div class="field">
              <label>Years of Experience</label>
              <input type="number" formControlName="yearsOfExperience" min="0" max="50" placeholder="e.g. 3" />
            </div>
            <div class="field">
              <label>Desired Salary (USD/year)</label>
              <input type="number" formControlName="desiredSalary" placeholder="e.g. 90000" />
            </div>
          </div>

          <div class="field-row">
            <div class="field">
              <label>Work Authorization</label>
              <select formControlName="workAuthorization">
                <option value="">Select...</option>
                <option value="US_CITIZEN">US Citizen</option>
                <option value="GREEN_CARD">Green Card</option>
                <option value="H1B">H1B Visa</option>
                <option value="OPT_CPT">OPT / CPT</option>
                <option value="OTHER">Other</option>
              </select>
            </div>
            <div class="field field--checkbox">
              <label class="checkbox-label">
                <input type="checkbox" formControlName="willingToRelocate" />
                Willing to Relocate
              </label>
            </div>
          </div>

          @if (saveState() === 'error') {
            <div class="banner banner--error">❌ Error saving — check the API is running.</div>
          }

          <button type="submit" class="btn-primary"
                  [disabled]="profileForm.invalid || saveState() === 'saving'">
            @switch (saveState()) {
              @case ('saving') { <span class="spinner"></span> Saving... }
              @case ('saved')  { ✅ Saved! }
              @case ('error')  { ❌ Error saving }
              @default         { 💾 Save Profile }
            }
          </button>
        </form>
      </div>

      <!-- ── Card 3: Resume Skill Profile ─────────────────────────────────────── -->
      <div class="card">
        <h2 class="card__title">
          <span class="card__icon">🎯</span> Resume Skill Profile
          <span class="card__hint">Optimizer will always showcase these skills prominently</span>
        </h2>

        <div class="form">
          <!-- Preferred Job Title -->
          <div class="field">
            <label>Preferred Job Title</label>
            <input [(ngModel)]="preferredJobTitle"
                   [ngModelOptions]="{standalone: true}"
                   placeholder="e.g. Senior Java Backend Engineer" />
            <span class="field-hint">Used in resume summary sentence 1. Leave blank to auto-detect from job.</span>
          </div>

          <!-- Primary Skills -->
          <div class="field">
            <label>Primary Skills <span class="skill-badge skill-badge--primary">Always showcased</span></label>
            <span class="field-hint">Skills that MUST appear in summary, first bullet of each experience, and Skills section.</span>
            <div class="tag-input" (click)="primaryInput.focus()">
              @for (skill of primarySkills(); track skill) {
                <span class="tag tag--primary">
                  {{ skill }}
                  <button type="button" class="tag__remove" (click)="removeSkill('primary', skill)">×</button>
                </span>
              }
              <input #primaryInput
                     class="tag-input__field"
                     placeholder="{{ primarySkills().length === 0 ? 'Type a skill and press Enter or comma...' : 'Add more...' }}"
                     (keydown)="onTagKeydown($event, 'primary')"
                     (blur)="flushTagInput($event, 'primary')" />
            </div>
          </div>

          <!-- Secondary Skills -->
          <div class="field">
            <label>Secondary Skills <span class="skill-badge skill-badge--secondary">Supporting evidence</span></label>
            <span class="field-hint">Supporting skills included in Skills section as complementary evidence.</span>
            <div class="tag-input" (click)="secondaryInput.focus()">
              @for (skill of secondarySkills(); track skill) {
                <span class="tag tag--secondary">
                  {{ skill }}
                  <button type="button" class="tag__remove" (click)="removeSkill('secondary', skill)">×</button>
                </span>
              }
              <input #secondaryInput
                     class="tag-input__field"
                     placeholder="{{ secondarySkills().length === 0 ? 'Type a skill and press Enter or comma...' : 'Add more...' }}"
                     (keydown)="onTagKeydown($event, 'secondary')"
                     (blur)="flushTagInput($event, 'secondary')" />
            </div>
          </div>

          @if (skillProfileSaveState() === 'error') {
            <div class="banner banner--error">❌ Error saving skill profile.</div>
          }

          <button type="button" class="btn-primary"
                  (click)="saveSkillProfile()"
                  [disabled]="skillProfileSaveState() === 'saving'">
            @switch (skillProfileSaveState()) {
              @case ('saving') { <span class="spinner"></span> Saving... }
              @case ('saved')  { ✅ Saved! }
              @case ('error')  { ❌ Error }
              @default         { 💾 Save Skill Profile }
            }
          </button>
        </div>
      </div>

    </div>
  `,
  styles: [`
    .settings { max-width: 800px; }
    .page-header { margin-bottom: 1.75rem; }
    h1 { margin: 0 0 0.25rem; font-size: 1.6rem; color: #1e1e2e; }
    .subtitle { margin: 0; color: #888; font-size: 0.875rem; }

    .card { background: #fff; border-radius: 12px; box-shadow: 0 1px 6px rgba(0,0,0,0.07); padding: 1.75rem; margin-bottom: 1.25rem; }
    .card__title { display: flex; align-items: center; gap: 0.5rem; margin: 0 0 1.25rem; font-size: 1rem; color: #1e1e2e; flex-wrap: wrap; }
    .card__icon { font-size: 1.1rem; }
    .card__hint { font-size: 0.78rem; color: #aaa; font-weight: 400; margin-left: auto; }

    /* Platforms grid */
    .platforms-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: 1rem; }

    .platform-tile {
      border: 1px solid #e5e7eb;
      border-radius: 10px;
      padding: 1rem;
      display: flex;
      flex-direction: column;
      gap: 0.85rem;
      background: #fafafa;
      transition: border-color 0.15s;
    }
    .platform-tile--connected {
      border-color: #bbf7d0;
      background: #f0fdf4;
    }

    .platform-tile__header {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .platform-logo {
      width: 40px;
      height: 40px;
      border-radius: 8px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      font-size: 1rem;
      color: #fff;
      flex-shrink: 0;
    }
    .platform-logo--linkedin { background: #0a66c2; }
    .platform-logo--dice     { background: #e8533a; }
    .platform-logo--naukri   { background: #3a99d5; }
    .platform-logo--indeed   { background: #2164f3; }

    .platform-tile__name { font-weight: 600; font-size: 0.95rem; color: #1e1e2e; }
    .platform-tile__status { font-size: 0.78rem; color: #888; display: flex; align-items: center; gap: 0.3rem; margin-top: 0.1rem; }

    .status-dot { width: 7px; height: 7px; border-radius: 50%; display: inline-block; }
    .status-dot--green { background: #22c55e; }
    .status-dot--grey  { background: #d1d5db; }

    .btn-disconnect {
      margin-left: auto;
      padding: 0.3rem 0.7rem;
      font-size: 0.75rem;
      background: #fee2e2;
      color: #991b1b;
      border: none;
      border-radius: 5px;
      cursor: pointer;
    }
    .btn-disconnect:hover:not(:disabled) { background: #fecaca; }
    .btn-disconnect:disabled { opacity: 0.6; cursor: not-allowed; }

    /* Platform form inside tile */
    .platform-form { display: flex; flex-direction: column; gap: 0.75rem; }

    .banner { padding: 0.75rem 1rem; border-radius: 8px; font-size: 0.875rem; margin-bottom: 1rem; display: flex; align-items: center; gap: 0.75rem; flex-wrap: wrap; }
    .banner--success { background: #f0fdf4; border: 1px solid #bbf7d0; color: #166534; }
    .banner--error   { background: #fef2f2; border: 1px solid #fecaca; color: #991b1b; }
    .banner--warn    { background: #fffbeb; border: 1px solid #fde68a; color: #92400e; }
    .banner__btn { padding: 0.25rem 0.75rem; background: rgba(0,0,0,0.08); border: none; border-radius: 4px; cursor: pointer; font-size: 0.8rem; }

    .form { display: flex; flex-direction: column; gap: 1rem; }
    .field-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .field { display: flex; flex-direction: column; gap: 0.35rem; }
    .field--required label { font-weight: 700; }
    label { font-size: 0.8rem; font-weight: 600; color: #444; text-transform: uppercase; letter-spacing: 0.04em; }
    input, select { padding: 0.65rem 0.85rem; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.9rem; background: #fafafa; }
    input:focus, select:focus { outline: none; border-color: #6366f1; background: #fff; box-shadow: 0 0 0 3px rgba(99,102,241,0.1); }
    .field-hint { font-size: 0.75rem; color: #f59e0b; font-style: italic; }
    .required-badge { background: #fef3c7; color: #92400e; font-size: 0.68rem; padding: 0.1rem 0.4rem; border-radius: 4px; font-weight: 600; margin-left: 0.4rem; text-transform: none; letter-spacing: 0; }

    .input-row { display: flex; gap: 0.5rem; }
    .input-row input { flex: 1; }
    .btn-toggle { padding: 0 0.75rem; background: #f3f4f6; border: 1px solid #e5e7eb; border-radius: 7px; cursor: pointer; font-size: 1rem; }

    .field--checkbox { justify-content: flex-end; padding-bottom: 0.1rem; }
    .checkbox-label { display: flex; align-items: center; gap: 0.5rem; font-size: 0.875rem; font-weight: 500; color: #444; text-transform: none; letter-spacing: 0; cursor: pointer; }
    .checkbox-label input[type="checkbox"] { width: 16px; height: 16px; accent-color: #6366f1; }

    .btn-primary { padding: 0.7rem 1.5rem; background: #6366f1; color: #fff; border: none; border-radius: 7px; font-size: 0.9rem; font-weight: 600; cursor: pointer; display: flex; align-items: center; gap: 0.5rem; width: fit-content; transition: background 0.15s; }
    .btn-primary:hover:not(:disabled) { background: #4f46e5; }
    .btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }
    .btn-sm { padding: 0.5rem 1.1rem; font-size: 0.85rem; }
    .btn-outline { padding: 0.55rem 1.25rem; background: transparent; border: 1px solid #e5e7eb; border-radius: 7px; font-size: 0.875rem; cursor: pointer; display: flex; align-items: center; gap: 0.4rem; width: fit-content; }
    .btn-outline:disabled { opacity: 0.5; cursor: not-allowed; }

    .advanced { margin-top: 0.25rem; border: 1px solid #e5e7eb; border-radius: 8px; overflow: hidden; }
    .advanced summary { padding: 0.65rem 1rem; cursor: pointer; font-size: 0.8rem; font-weight: 600; color: #555; background: #f8f8fb; list-style: none; }
    .advanced__body { padding: 1rem; display: flex; flex-direction: column; gap: 0.75rem; }
    .hint { font-size: 0.8rem; color: #888; margin: 0; line-height: 1.5; }
    code { background: #f3f4f6; padding: 0.1rem 0.35rem; border-radius: 3px; font-size: 0.8rem; }

    .spinner { display: inline-block; width: 14px; height: 14px; border: 2px solid rgba(255,255,255,0.35); border-top-color: currentColor; border-radius: 50%; animation: spin 0.7s linear infinite; }
    .spinner--sm { border-color: rgba(0,0,0,0.15); border-top-color: #555; }
    @keyframes spin { to { transform: rotate(360deg); } }

    /* Tag-input */
    .tag-input {
      display: flex; flex-wrap: wrap; gap: 0.4rem; align-items: center;
      padding: 0.5rem 0.75rem; border: 1px solid #e5e7eb; border-radius: 7px;
      background: #fafafa; cursor: text; min-height: 42px;
      transition: border-color 0.15s, box-shadow 0.15s;
    }
    .tag-input:focus-within { border-color: #6366f1; background: #fff; box-shadow: 0 0 0 3px rgba(99,102,241,0.1); }
    .tag-input__field { border: none; outline: none; background: transparent; font-size: 0.875rem; flex: 1; min-width: 160px; padding: 0.1rem 0; }

    .tag { display: inline-flex; align-items: center; gap: 0.25rem; padding: 0.2rem 0.55rem; border-radius: 20px; font-size: 0.78rem; font-weight: 500; }
    .tag--primary   { background: #ede9fe; color: #5b21b6; }
    .tag--secondary { background: #e0f2fe; color: #0369a1; }
    .tag__remove { background: none; border: none; cursor: pointer; font-size: 0.9rem; line-height: 1; padding: 0 0.1rem; color: inherit; opacity: 0.6; }
    .tag__remove:hover { opacity: 1; }

    .skill-badge { font-size: 0.68rem; padding: 0.1rem 0.4rem; border-radius: 4px; font-weight: 600; margin-left: 0.4rem; text-transform: none; letter-spacing: 0; }
    .skill-badge--primary   { background: #ede9fe; color: #5b21b6; }
    .skill-badge--secondary { background: #e0f2fe; color: #0369a1; }

    .setup-banner { display: flex; align-items: flex-start; gap: 1rem; background: #fffbeb; border: 2px solid #fbbf24; border-radius: 10px; padding: 1rem 1.25rem; margin-bottom: 1.5rem; }
    .setup-banner__icon { font-size: 1.5rem; line-height: 1; }
    .setup-banner strong { display: block; color: #92400e; font-size: 0.95rem; margin-bottom: 0.2rem; }
    .setup-banner p { margin: 0; color: #78350f; font-size: 0.85rem; }
  `],
})
export class SettingsComponent implements OnInit {
  private readonly fb              = inject(FormBuilder);
  private readonly settingsService = inject(SettingsService);
  private readonly authService     = inject(AuthService);
  private readonly router          = inject(Router);
  private readonly route           = inject(ActivatedRoute);

  readonly isSetupMode = signal(false);

  // ── Shared signals ──────────────────────────────────────────────────────────
  readonly platforms       = signal<PlatformStatus>({ linkedIn: false, dice: false, naukri: false, indeed: false });
  readonly saveState       = signal<SaveState>('idle');

  // ── LinkedIn signals ────────────────────────────────────────────────────────
  readonly loginState      = signal<LoginState>('idle');
  readonly loginError      = signal('');
  readonly cookieState     = signal<CookieState>('idle');
  readonly cookieValue     = signal('');
  readonly showPassword    = signal(false);
  readonly showCookie      = signal(false);
  readonly disconnectState = signal<'idle' | 'disconnecting'>('idle');

  // ── Dice signals ────────────────────────────────────────────────────────────
  readonly showDiceCookie  = signal(false);
  readonly diceSaveState   = signal<'idle' | 'saving'>('idle');
  diceCookieValue = '';

  // ── Naukri signals ──────────────────────────────────────────────────────────
  readonly showNaukriPwd   = signal(false);
  readonly naukriSaveState = signal<'idle' | 'saving'>('idle');

  // ── Indeed signals ──────────────────────────────────────────────────────────
  readonly showIndeedCookie = signal(false);
  readonly indeedSaveState  = signal<'idle' | 'saving'>('idle');
  indeedCookieValue = '';

  // ── Skill Profile signals ────────────────────────────────────────────────────
  readonly primarySkills          = signal<string[]>([]);
  readonly secondarySkills        = signal<string[]>([]);
  readonly skillProfileSaveState  = signal<SaveState>('idle');
  preferredJobTitle = '';

  readonly loginForm = this.fb.group({
    email:    ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(4)]],
  });

  readonly naukriForm = this.fb.group({
    naukriEmail:    ['', [Validators.required, Validators.email]],
    naukriPassword: ['', [Validators.required, Validators.minLength(4)]],
  });

  readonly profileForm = this.fb.group({
    name:                ['', Validators.required],
    email:               ['', [Validators.required, Validators.email]],
    phone:               ['', Validators.required],
    yearsOfExperience:   [null as number | null],
    desiredSalary:       [null as number | null],
    workAuthorization:   [''],
    willingToRelocate:   [false],
  });

  ngOnInit(): void {
    this.isSetupMode.set(this.route.snapshot.queryParamMap.has('setup'));

    this.settingsService.getSettings().subscribe((data) => {
      if (data.platforms) this.platforms.set(data.platforms);
      if (data.profile) this.profileForm.patchValue(data.profile);
      if (data.skillProfile) {
        this.primarySkills.set(this.parseCsv(data.skillProfile.primarySkills));
        this.secondarySkills.set(this.parseCsv(data.skillProfile.secondarySkills));
        this.preferredJobTitle = data.skillProfile.preferredJobTitle ?? '';
      }
    });
  }

  private parseCsv(csv: string | null | undefined): string[] {
    if (!csv?.trim()) return [];
    return csv.split(',').map(s => s.trim()).filter(s => s.length > 0);
  }

  // ── LinkedIn ────────────────────────────────────────────────────────────────

  loginWithCredentials(): void {
    if (this.loginForm.invalid) return;
    this.loginState.set('logging-in');
    const { email, password } = this.loginForm.getRawValue();

    this.settingsService.loginWithCredentials({ email: email!, password: password! }).subscribe({
      next: (res) => {
        if (res.success) {
          this.loginState.set('success');
          this.platforms.update(p => ({ ...p, linkedIn: true }));
          this.authService.markLinkedInSetup();
          if (this.isSetupMode()) {
            setTimeout(() => this.router.navigate(['/job-search']), 800);
          }
        } else if (res.error === 'needs-2fa') {
          this.loginState.set('needs-2fa');
        } else {
          this.loginError.set(res.error ?? 'Login failed.');
          this.loginState.set('error');
        }
      },
      error: (err: HttpErrorResponse) => {
        this.loginError.set(err.status === 0 ? 'Cannot reach the API.' : 'Login failed. Check credentials.');
        this.loginState.set('error');
      },
    });
  }

  validateCookie(): void {
    if (!this.cookieValue()) return;
    this.cookieState.set('checking');

    this.settingsService.validateCookie(this.cookieValue()).subscribe({
      next: (res) => this.cookieState.set(res.valid ? 'valid' : 'invalid'),
      error: () => this.cookieState.set('invalid'),
    });
  }

  disconnectLinkedIn(): void {
    this.disconnectState.set('disconnecting');
    this.settingsService.clearLinkedInSession().subscribe({
      next: () => {
        this.platforms.update(p => ({ ...p, linkedIn: false }));
        this.loginState.set('idle');
        this.disconnectState.set('idle');
      },
      error: () => this.disconnectState.set('idle'),
    });
  }

  // ── Dice ────────────────────────────────────────────────────────────────────

  saveDice(): void {
    if (!this.diceCookieValue) return;
    this.diceSaveState.set('saving');
    this.settingsService.savePlatformCredentials({ diceCookie: this.diceCookieValue }).subscribe({
      next: () => {
        this.platforms.update(p => ({ ...p, dice: true }));
        this.diceSaveState.set('idle');
        this.diceCookieValue = '';
      },
      error: () => this.diceSaveState.set('idle'),
    });
  }

  // ── Naukri ──────────────────────────────────────────────────────────────────

  saveNaukri(): void {
    if (this.naukriForm.invalid) return;
    this.naukriSaveState.set('saving');
    const { naukriEmail, naukriPassword } = this.naukriForm.getRawValue();
    this.settingsService.savePlatformCredentials({ naukriEmail: naukriEmail!, naukriPassword: naukriPassword! }).subscribe({
      next: () => {
        this.platforms.update(p => ({ ...p, naukri: true }));
        this.naukriSaveState.set('idle');
        this.naukriForm.reset();
      },
      error: () => this.naukriSaveState.set('idle'),
    });
  }

  // ── Indeed ──────────────────────────────────────────────────────────────────

  saveIndeed(): void {
    if (!this.indeedCookieValue) return;
    this.indeedSaveState.set('saving');
    this.settingsService.savePlatformCredentials({ indeedCookie: this.indeedCookieValue }).subscribe({
      next: () => {
        this.platforms.update(p => ({ ...p, indeed: true }));
        this.indeedSaveState.set('idle');
        this.indeedCookieValue = '';
      },
      error: () => this.indeedSaveState.set('idle'),
    });
  }

  // ── Generic disconnect ───────────────────────────────────────────────────────

  disconnectPlatform(platform: 'dice' | 'naukri' | 'indeed'): void {
    const payload =
      platform === 'dice'   ? { diceCookie: '' } :
      platform === 'naukri' ? { naukriEmail: '', naukriPassword: '' } :
                              { indeedCookie: '' };

    this.settingsService.savePlatformCredentials(payload).subscribe({
      next: () => this.platforms.update(p => ({ ...p, [platform]: false })),
    });
  }

  // ── Profile ──────────────────────────────────────────────────────────────────

  saveProfile(): void {
    if (this.profileForm.invalid) return;
    this.saveState.set('saving');
    const profile = this.profileForm.getRawValue() as any;
    const cookie  = this.cookieState() === 'valid' ? this.cookieValue() : undefined;

    this.settingsService.saveSettings(profile, cookie).subscribe({
      next: () => {
        this.saveState.set('saved');
        if (cookie) this.platforms.update(p => ({ ...p, linkedIn: true }));
        setTimeout(() => this.saveState.set('idle'), 2500);
      },
      error: () => this.saveState.set('error'),
    });
  }

  // ── Skill Profile ─────────────────────────────────────────────────────────────

  onTagKeydown(event: KeyboardEvent, list: 'primary' | 'secondary'): void {
    if (event.key === 'Enter' || event.key === ',') {
      event.preventDefault();
      const input = event.target as HTMLInputElement;
      this.addTag(input.value, list);
      input.value = '';
    } else if (event.key === 'Backspace') {
      const input = event.target as HTMLInputElement;
      if (!input.value) {
        const skills = list === 'primary' ? this.primarySkills() : this.secondarySkills();
        if (skills.length > 0) this.removeSkill(list, skills[skills.length - 1]);
      }
    }
  }

  flushTagInput(event: FocusEvent, list: 'primary' | 'secondary'): void {
    const input = event.target as HTMLInputElement;
    if (input.value.trim()) {
      this.addTag(input.value, list);
      input.value = '';
    }
  }

  private addTag(value: string, list: 'primary' | 'secondary'): void {
    const skill = value.replace(/,/g, '').trim();
    if (!skill) return;
    const signal = list === 'primary' ? this.primarySkills : this.secondarySkills;
    if (!signal().includes(skill)) signal.update(s => [...s, skill]);
  }

  removeSkill(list: 'primary' | 'secondary', skill: string): void {
    const sig = list === 'primary' ? this.primarySkills : this.secondarySkills;
    sig.update(s => s.filter(x => x !== skill));
  }

  saveSkillProfile(): void {
    this.skillProfileSaveState.set('saving');
    const profile = {
      primarySkills:     this.primarySkills().join(', ') || null,
      secondarySkills:   this.secondarySkills().join(', ') || null,
      preferredJobTitle: this.preferredJobTitle.trim() || null,
    };
    this.settingsService.saveSkillProfile(profile).subscribe({
      next: () => {
        this.skillProfileSaveState.set('saved');
        setTimeout(() => this.skillProfileSaveState.set('idle'), 2500);
      },
      error: () => this.skillProfileSaveState.set('error'),
    });
  }
}
