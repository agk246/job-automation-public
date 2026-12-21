import { Injectable, inject } from '@angular/core';
import { ApiService } from './api.service';
import { Application, ApplicationStats } from '../models/application.model';

@Injectable({ providedIn: 'root' })
export class ApplicationService {
  private readonly api = inject(ApiService);

  // GET /api/applications
  getAll() {
    return this.api.get<Application[]>('applications');
  }

  // GET /api/applications/stats
  getStats() {
    return this.api.get<ApplicationStats>('applications/stats');
  }

  // PATCH /api/applications/{id}/status → applied
  markApplied(id: number) {
    return this.api.patch<void>(`applications/${id}/status`, { status: 'Applied' });
  }

  // DELETE /api/applications/{appId}
  delete(appId: string) {
    return this.api.delete<void>(`applications/${appId}`);
  }
}
