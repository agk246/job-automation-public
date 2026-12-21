import { Injectable, inject } from '@angular/core';
import { ApiService } from './api.service';
import { Job, JobSearchFilter } from '../models/job.model';

export interface ApplyResult {
  jobId: string;
  status: 'applied' | 'skipped' | 'error';
  message?: string;
}

export interface JobSearchResponse {
  jobs: Job[];
  sessionExpired: boolean;
}

@Injectable({ providedIn: 'root' })
export class JobService {
  private readonly api = inject(ApiService);

  // GET /api/jobs/search
  // localOnly=true → queries DB only (no LinkedIn scrape)
  search(filter: JobSearchFilter) {
    return this.api.get<JobSearchResponse>('jobs/search', {
      keywords:        filter.keywords,
      location:        filter.location,
      remote:          filter.remote,
      maxApplications: filter.maxApplications,
      experienceLevel: filter.experienceLevel,
      datePosted:      filter.datePosted,
      blacklist:       filter.blacklist,
      localOnly:       filter.localOnly    ?? false,
      easyApplyOnly:   filter.easyApplyOnly ?? false,
    });
  }

  // POST /api/apply/:id
  applyOne(jobId: string) {
    return this.api.post<ApplyResult>(`apply/${jobId}`, {});
  }

  // POST /api/apply/batch
  applyBatch(jobIds: string[]) {
    return this.api.post<ApplyResult[]>('apply/batch', { jobIds });
  }

  // POST /api/jobs/open — opens the job URL in the user's stored LinkedIn session browser
  openInBrowser(url: string) {
    return this.api.post<void>('jobs/open', { url });
  }
}
