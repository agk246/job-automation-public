import { Injectable, signal } from '@angular/core';
import { Job } from '../models/job.model';

export interface JobRow extends Job {
  applyState:  'idle' | 'applying' | 'applied' | 'skipped' | 'error';
  applyMessage?: string;
  expanded?:   boolean;
  opening?:    boolean;
}

export type SearchState = 'idle' | 'searching' | 'done' | 'error';
export type BatchState  = 'idle' | 'running' | 'done';

export interface SearchFormSnapshot {
  keywords:        string;
  location:        string;
  experienceLevel: string;
  datePosted:      string;
  maxApplications: number;
  blacklist:       string;
  remote:          boolean;
  localOnly:       boolean;
}

@Injectable({ providedIn: 'root' })
export class JobSearchStateService {
  readonly jobs               = signal<JobRow[]>([]);
  readonly searchState        = signal<SearchState>('idle');
  readonly batchState         = signal<BatchState>('idle');
  readonly lastSearchWasLocal = signal(false);
  readonly sessionExpired     = signal(false);

  // Persists the last form values so they're restored on revisit
  formSnapshot: SearchFormSnapshot | null = null;
}
