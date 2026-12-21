export interface OptimizeResumeRequest {
  resumeText: string;
  jobId?: string;
  rawJobText?: string;
}

export interface ExtractJobRequest {
  jobId?: string;
  rawJobText?: string;
}

export type GapLevel = 'Strong' | 'Moderate' | 'Critical' | 'Weak';
export type SkillCoverage = 'DIRECT' | 'PARTIAL' | 'GAP';
export type SkillCategory =
  | 'Language' | 'Framework' | 'Database' | 'Cloud' | 'DevOps'
  | 'AI' | 'DataEngineering' | 'Automation' | 'Security'
  | 'Tool' | 'Testing' | 'Architecture' | 'Messaging' | 'OperatingSystem' | 'Other';

export interface ClassifiedSkill {
  skill: string;
  category: SkillCategory;
}

export interface GapAssessmentItem {
  requirement: string;
  yourProfile: string;
  gapLevel: GapLevel;
}

export interface SkillCoverageItem {
  skill: string;
  coverage: SkillCoverage;
  evidence: string;
  matchType?: string;  // 'semantic' when upgraded via embedding cosine similarity
}

export interface SkillCoverageReport {
  skillCoverage: SkillCoverageItem[];
}

export interface JobInsights {
  techSkills: string[];
  softSkills: string[];
  keyResponsibilities: string[];
  yearsRequired: string;
  experienceSignals: string[];
}

/** Returned by POST /api/resume/extract */
export interface JobExtractionResult {
  technicalSkills: string[];
  tools: string[];
  softSkills: string[];
  responsibilities: string[];
}

export interface TrainingImpact {
  newSkillsFromJd: string[];
  newSkillsFromResume: string[];
  memoryInjectedSkills: string[];
  aiVerifiedSkills: string[];
  totalInDb: number;
}

export interface OptimizeResumeResult {
  versionId: string;
  tailoredResume: string;
  matchedSkills: string[];
  missingSkills: string[];
  suggestions: string[];
  matchScoreBefore: number;
  matchScoreAfter: number;
  gapAssessment: GapAssessmentItem[];
  jobInsights: JobInsights | null;
  skillCoverage: SkillCoverageReport | null;
  classifiedSkills: ClassifiedSkill[];
  training?: TrainingImpact | null;
}

// ── Multi-role optimization ───────────────────────────────────────────────

export interface MultiRoleOptimizeRequest {
  resumeText: string;
  jobId?:     string;
  rawJobText?: string;
  topN?:      number;
}

export interface RoleVariantResult {
  roleName:       string;   // "Backend" | "FullStack" | "CloudDevOps" | "Frontend" | "DataAnalyst"
  displayName:    string;   // "Backend Engineer", "Full Stack Developer", etc.
  tailoredResume: string;
  atsScore:       number;
  confidence:     number;   // how well master resume fits this role (0–100)
  keyStrengths:   string[];
  suggestions:    string[];
}

export interface MultiRoleOptimizeResult {
  variants:  RoleVariantResult[];  // sorted by atsScore descending
  bestRole:  string;
  bestScore: number;
}

export interface ResumeVersionSummary {
  id: string;
  jobTitle: string;
  company: string;
  matchScoreBefore: number;
  matchScoreAfter: number;
  createdAt: string;
}

export interface JobPickerItem {
  id: string;
  title: string;
  company: string;
  hasDetails: boolean;
  tailoredResume?: string | null;
  createdAt?: string | null;        // date saved to DB  (yyyy-MM-dd)
  postedDate?: string | null;       // original LinkedIn posted date (text)
  lastAppliedAt?: string | null;    // last status change date (yyyy-MM-dd)
  applicationStatus?: string | null; // Saved | Applied | Skipped etc.
}

// ── Market Skills ─────────────────────────────────────────────────────────────

export interface SkillSummary {
  skill: string;
  jobDomain: string;
  frequencyCount: number;
  gapCount: number;
  matchCount: number;
  lastSeenAt: string;    // ISO datetime — last optimization that referenced this skill
  isAiVerified: boolean;
  createdAt: string;     // ISO datetime — when skill was first discovered (never changes)
  source: string;        // 'JobDescription' | 'Resume'
}

export interface SkillCategoryGroup {
  category: SkillCategory;
  skills: SkillSummary[];
}
