import { Routes } from '@angular/router';

export const JOB_SEARCH_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./job-search.component').then((m) => m.JobSearchComponent),
  },
];
