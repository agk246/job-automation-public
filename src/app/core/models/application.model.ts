// Matches README Application interface (stored in SQLite)
export interface Application {
  id:              number;
  appId:           string;   // real Guid — used for delete
  job_id:          string;
  title:           string;
  company:         string;
  location?:       string;
  url:             string;
  status:          ApplicationStatus;
  applied_at?:     string;
  tailoredResume?: string | null;
  matchScore?:     number | null;
  optimizedAt?:    string | null;  // ISO date of latest resume optimization
}

export type ApplicationStatus = 'saved' | 'optimized' | 'applied' | 'skipped' | 'error';

// Matches GET /api/applications/stats response
export interface ApplicationStats {
  total:        number;
  saved:        number;
  applied:      number;
  skipped:      number;
  errors:       number;
  appliedToday: number;
}
