import { Injectable, inject } from '@angular/core';
import { ApiService } from './api.service';
import {
  OptimizeResumeRequest, OptimizeResumeResult,
  ResumeVersionSummary, JobPickerItem,
  ExtractJobRequest, JobExtractionResult,
  MultiRoleOptimizeRequest, MultiRoleOptimizeResult,
  SkillCategoryGroup,
} from '../models/resume.model';

@Injectable({ providedIn: 'root' })
export class ResumeService {
  private readonly api = inject(ApiService);

  optimize(req: OptimizeResumeRequest) {
    return this.api.post<OptimizeResumeResult>('resume/optimize', req);
  }

  multiRoleOptimize(req: MultiRoleOptimizeRequest) {
    return this.api.post<MultiRoleOptimizeResult>('resume/multi-role', req);
  }

  extractJob(req: ExtractJobRequest) {
    return this.api.post<JobExtractionResult>('resume/extract', req);
  }

  getJobs(q?: string) {
    const url = q ? `resume/jobs?q=${encodeURIComponent(q)}` : 'resume/jobs';
    return this.api.get<JobPickerItem[]>(url);
  }

  getVersions() {
    return this.api.get<ResumeVersionSummary[]>('resume/versions');
  }

  getMarketSkills(domain?: string) {
    const url = domain ? `resume/market-skills?domain=${encodeURIComponent(domain)}` : 'resume/market-skills';
    return this.api.get<SkillCategoryGroup[]>(url);
  }
}
