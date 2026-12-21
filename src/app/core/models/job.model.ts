// Matches README Job interface + .NET JobDto
export interface Job {
  id: string;
  title: string;
  company: string;
  location: string;
  url: string;
  easyApply: boolean;
  status: JobApplyStatus;
  salary?: string;
  jobType?: string;
  matchScore?: number;
  createdAt?: string;
  description?: string;
  rolesAndResponsibilities?: string;
  requiredSkills?: string;
  niceToHaveSkills?: string;
  benefits?: string;
  seniorityLevel?: string;
  employmentType?: string;
  postedDate?: string;
  applicantCount?: number;
  companyIndustry?: string;
}

export type JobApplyStatus = 'pending' | 'applied' | 'skipped' | 'error';

export enum JobType {
  FullTime  = 'FullTime',
  PartTime  = 'PartTime',
  Contract  = 'Contract',
  Remote    = 'Remote',
  Hybrid    = 'Hybrid',
}

// Matches README search query params
export interface JobSearchFilter {
  keywords:         string;
  location:         string;
  remote:           boolean;
  maxApplications:  number;
  experienceLevel:  string;   // '1'–'6'
  datePosted:       string;   // 'r86400' | 'r604800' | 'r2592000'
  blacklist:        string;   // comma-separated
  localOnly?:       boolean;  // true = query DB only, skip LinkedIn scrape
  easyApplyOnly?:   boolean;  // true = LinkedIn Easy Apply jobs only
}
