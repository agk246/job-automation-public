// ── App auth models (used by AuthService + register/login components) ──────────

export interface User {
  id:                string;
  email:             string;
  firstName:         string;
  lastName:          string;
  roles:             string[];
  hasLinkedInSetup?: boolean;
}

export interface LoginRequest {
  email:    string;
  password: string;
}

export interface LoginResponse {
  accessToken:  string;
  refreshToken: string;
  expiresIn:    number;
  user:         User;
}

export interface RegisterRequest {
  email:     string;
  password:  string;
  firstName: string;
  lastName:  string;
}

// ── LinkedIn automation models ─────────────────────────────────────────────────

// Matches README UserProfile interface (auto-fills Easy Apply forms)
export interface UserProfile {
  name:                string;
  email:               string;
  phone:               string;
  yearsOfExperience?:  number;
  desiredSalary?:      number;
  workAuthorization?:  string;
  willingToRelocate?:  boolean;
}

export interface SearchPreferences {
  keywords?:        string;
  location?:        string;
  experienceLevel?: string;
  datePosted?:      string;
  maxResults:       number;
  blacklist?:       string;
  remote:           boolean;
}

export interface PlatformStatus {
  linkedIn: boolean;
  dice:     boolean;
  naukri:   boolean;
  indeed:   boolean;
}

export interface PlatformCredentials {
  diceCookie?:    string;
  naukriEmail?:   string;
  naukriPassword?: string;
  indeedCookie?:  string;
}

export interface SkillProfile {
  primarySkills:     string | null;
  secondarySkills:   string | null;
  preferredJobTitle: string | null;
}

// Matches GET /api/settings response
export interface SettingsData {
  profile:            UserProfile | null;
  hasCookie:          boolean;
  searchPreferences:  SearchPreferences | null;
  platforms:          PlatformStatus | null;
  skillProfile:       SkillProfile | null;
}

export interface LinkedInLoginRequest {
  email:    string;
  password: string;
}

export interface LinkedInLoginResponse {
  success:  boolean;
  error?:   string;    // 'needs-2fa' | error message
}

export interface CookieValidateResponse {
  valid: boolean;
}
