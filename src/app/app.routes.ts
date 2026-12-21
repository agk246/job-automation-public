import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { linkedInSetupGuard } from './core/guards/linkedin-setup.guard';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./layout/shell/shell.component').then((m) => m.ShellComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadChildren: () =>
          import('./features/dashboard/dashboard.routes').then((m) => m.DASHBOARD_ROUTES),
      },
      {
        path: 'job-search',
        canActivate: [linkedInSetupGuard],
        loadChildren: () =>
          import('./features/job-search/job-search.routes').then((m) => m.JOB_SEARCH_ROUTES),
      },
      {
        path: 'applications',
        loadChildren: () =>
          import('./features/applications/applications.routes').then((m) => m.APPLICATIONS_ROUTES),
      },
      {
        path: 'settings',
        loadChildren: () =>
          import('./features/settings/settings.routes').then((m) => m.SETTINGS_ROUTES),
      },
      {
        path: 'resume',
        loadChildren: () =>
          import('./features/resume/resume.routes').then((m) => m.RESUME_ROUTES),
      },
    ],
  },
  { path: '**', redirectTo: 'dashboard' },
];
