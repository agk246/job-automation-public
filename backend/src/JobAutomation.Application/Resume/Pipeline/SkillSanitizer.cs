using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

/// <summary>
/// Filters out non-skill strings that the AI extraction occasionally picks up
/// from job-posting boilerplate: city/state names, posting dates, job titles,
/// salary ranges, and other metadata that belongs in RequiredRoles or nowhere.
/// </summary>
public static class SkillSanitizer
{
  // ── Public entry point ─────────────────────────────────────────────────

  /// <summary>
  /// Strips trailing punctuation/whitespace so "ability to manage teams," becomes
  /// "ability to manage teams". CamelCase normalisation (SpringBoot → Spring Boot)
  /// is handled by SkillNormalizer.SeedMap + DetectNewVariants, not here.
  /// </summary>
  public static string Normalize(string? raw)
  {
    if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
    return raw.Trim().TrimEnd(',', '.', ';', ':', '!', '?', ' ');
  }


  /// <summary>
  /// Returns true only when <paramref name="raw"/> is a genuine skill name.
  /// Call before recording or classifying any extracted string.
  /// </summary>
  public static bool IsValid(string? raw)
  {
    if (string.IsNullOrWhiteSpace(raw)) return false;

    var s = raw.Trim();

    // Reject obvious sentence fragments
    if (s.Length > 60)     return false;
    if (s.Length < 2)      return false;

    // Contains a comma — usually "Dallas, TX" or "Posted on March 30, 2024"
    if (s.Contains(','))   return false;

    var lower = s.ToLowerInvariant();

    // ── Date / posting metadata ──────────────────────────────────────────
    if (DatePrefixes.Any(p => lower.StartsWith(p)))           return false;
    if (MonthNames.Any(m => lower.Contains(m)))               return false;
    if (PostingMetaRx.IsMatch(lower))                         return false;
    if (YearOnlyRx.IsMatch(s))                                return false;   // bare "2024"

    // ── Geographic names ─────────────────────────────────────────────────
    if (UsStates.Contains(s))                                 return false;
    if (CommonCities.Contains(s))                             return false;
    if (GeoSuffixRx.IsMatch(lower))                           return false;   // "based in X", "located in X"

    // ── Job-title patterns (these belong in RequiredRoles, not skills) ───
    if (JobTitleSuffixes.Any(t => lower.EndsWith(t)))         return false;
    if (JobTitlePrefixes.Any(t => lower.StartsWith(t)))       return false;

    // ── Salary / compensation ────────────────────────────────────────────
    if (SalaryRx.IsMatch(s))                                  return false;

    return true;
  }

  /// <summary>Convenience overload — filters a list in place.</summary>
  public static List<string> Filter(IEnumerable<string> skills) =>
      skills.Where(IsValid).ToList();

  // ── Date / metadata ────────────────────────────────────────────────────

  private static readonly HashSet<string> DatePrefixes = new(StringComparer.OrdinalIgnoreCase)
  {
    "posted", "apply", "about ", "location", "salary", "benefits",
    "remote", "hybrid", "on-site", "full-time", "part-time", "contract",
    "permanent", "urgent", "immediate", "opening", "requisition",
    "job id", "job ref", "ref:", "req:", "date:", "closing date",
    "deadline", "start date", "months ago", "days ago", "week ago", "hours ago",
  };

  private static readonly HashSet<string> MonthNames = new(StringComparer.OrdinalIgnoreCase)
  {
    "january","february","march","april","may","june",
    "july","august","september","october","november","december",
    "jan","feb","mar","apr","jun","jul","aug","sep","oct","nov","dec",
  };

  private static readonly Regex PostingMetaRx = new(
      @"^(posted|apply\s+by|closing|deadline|\d+\s+(days?|weeks?|months?)\s+ago|about\s+the\s+(role|company|job))",
      RegexOptions.Compiled | RegexOptions.IgnoreCase);

  private static readonly Regex YearOnlyRx = new(
      @"^(19|20)\d{2}$", RegexOptions.Compiled);

  // ── Geographic ─────────────────────────────────────────────────────────

  private static readonly HashSet<string> UsStates = new(StringComparer.OrdinalIgnoreCase)
  {
    "Alabama","Alaska","Arizona","Arkansas","California","Colorado","Connecticut",
    "Delaware","Florida","Georgia","Hawaii","Idaho","Illinois","Indiana","Iowa",
    "Kansas","Kentucky","Louisiana","Maine","Maryland","Massachusetts","Michigan",
    "Minnesota","Mississippi","Missouri","Montana","Nebraska","Nevada",
    "New Hampshire","New Jersey","New Mexico","New York","North Carolina",
    "North Dakota","Ohio","Oklahoma","Oregon","Pennsylvania","Rhode Island",
    "South Carolina","South Dakota","Tennessee","Texas","Utah","Vermont",
    "Virginia","Washington","West Virginia","Wisconsin","Wyoming",
    // Abbreviations
    "AL","AK","AZ","AR","CA","CO","CT","DE","FL","GA","HI","ID","IL","IN",
    "IA","KS","KY","LA","ME","MD","MA","MI","MN","MS","MO","MT","NE","NV",
    "NH","NJ","NM","NY","NC","ND","OH","OK","OR","PA","RI","SC","SD","TN",
    "TX","UT","VT","VA","WA","WV","WI","WY","DC",
    // Countries / regions commonly appearing in postings
    "United States","USA","United Kingdom","UK","Canada","India","Australia",
    "Germany","France","Netherlands","Singapore","Remote",
  };

  private static readonly HashSet<string> CommonCities = new(StringComparer.OrdinalIgnoreCase)
  {
    "Dallas","Houston","Austin","San Antonio","Fort Worth",
    "New York","Los Angeles","Chicago","Phoenix","Philadelphia",
    "San Diego","San Jose","San Francisco","Seattle","Denver",
    "Nashville","Atlanta","Boston","Miami","Portland",
    "Minneapolis","Detroit","Las Vegas","Memphis","Baltimore",
    "Louisville","Milwaukee","Albuquerque","Tucson","Fresno",
    "Sacramento","Kansas City","Mesa","Omaha","Colorado Springs",
    "Raleigh","Charlotte","Indianapolis","Columbus","Washington",
    "Bengaluru","Bangalore","Mumbai","Pune","Hyderabad","Chennai",
    "Delhi","Noida","Gurugram","Gurgaon",
    "London","Manchester","Birmingham","Leeds","Glasgow",
    "Toronto","Vancouver","Montreal","Calgary",
    "Sydney","Melbourne","Brisbane",
  };

  private static readonly Regex GeoSuffixRx = new(
      @"(based in|located in|office in|onsite in|remote from|relocation to)\s+\w+",
      RegexOptions.Compiled | RegexOptions.IgnoreCase);

  // ── Job title patterns ─────────────────────────────────────────────────

  private static readonly HashSet<string> JobTitleSuffixes = new(StringComparer.OrdinalIgnoreCase)
  {
    "engineer","developer","manager","director","analyst","architect",
    "specialist","consultant","lead","officer","coordinator","executive",
    "associate","administrator","officer","representative","advisor",
    "recruiter","scientist","researcher","designer","strategist",
  };

  private static readonly HashSet<string> JobTitlePrefixes = new(StringComparer.OrdinalIgnoreCase)
  {
    "junior","senior","principal","staff","lead","head of","vp of",
    "chief","cto","ceo","cio","svp","evp","director of","manager of",
  };

  // ── Salary ─────────────────────────────────────────────────────────────

  private static readonly Regex SalaryRx = new(
      @"(\$|£|€|usd|gbp|eur)\s*\d|(\d+k?\s*(–|-|to)\s*\d+k?\s*(usd|gbp|eur|per\s+year|per\s+annum|pa|annually))",
      RegexOptions.Compiled | RegexOptions.IgnoreCase);
}
