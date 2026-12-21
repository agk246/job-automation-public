using System;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

var dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "JobAutomation.API", "JobAutomation.db"));

if (!File.Exists(dbPath)) { Console.WriteLine($"DB not found: {dbPath}"); return; }

using var conn = new SqliteConnection($"Data Source={dbPath}");
conn.Open();

// Show a sample of what's currently "Other" so we can see what will be fixed
Run("Sample of 'Other' skills (will be re-classified on next app start)",
    "SELECT Skill, Category, JobDomain, FrequencyCount FROM DiscoveredSkills WHERE Category = 'Other' ORDER BY FrequencyCount DESC LIMIT 30");

void Run(string label, string sql)
{
    Console.WriteLine($"\n=== {label} ===");
    using var cmd = conn.CreateCommand();
    cmd.CommandText = sql;
    using var r = cmd.ExecuteReader();
    var cols = Enumerable.Range(0, r.FieldCount).Select(i => r.GetName(i)).ToList();
    Console.WriteLine(string.Join(" | ", cols.Select(c => c.PadRight(18))));
    Console.WriteLine(new string('-', 80));
    while (r.Read())
        Console.WriteLine(string.Join(" | ", Enumerable.Range(0, r.FieldCount).Select(i => (r.GetValue(i)?.ToString() ?? "NULL").PadRight(18))));
}

Run("DiscoveredSkills Summary",
    "SELECT COUNT(*) TotalSkills, " +
    "SUM(CASE WHEN Category IS NOT NULL THEN 1 ELSE 0 END) WithCategory, " +
    "SUM(CASE WHEN Category IS NULL THEN 1 ELSE 0 END) NeedsAI " +
    "FROM DiscoveredSkills");

Run("Skills by Category",
    "SELECT COALESCE(Category,'(null)') Category, COUNT(*) Count " +
    "FROM DiscoveredSkills GROUP BY Category ORDER BY Count DESC");

Run("Skills by Domain",
    "SELECT JobDomain, COUNT(*) Count FROM DiscoveredSkills " +
    "GROUP BY JobDomain ORDER BY Count DESC");

Run("Top 20 Most Frequent Skills",
    "SELECT Skill, Category, JobDomain, FrequencyCount, GapCount, MatchCount " +
    "FROM DiscoveredSkills ORDER BY FrequencyCount DESC LIMIT 20");

Run("SkillSynonyms Summary",
    "SELECT COUNT(*) TotalSynonyms, " +
    "SUM(CASE WHEN Category IS NOT NULL THEN 1 ELSE 0 END) Categorized, " +
    "SUM(CASE WHEN Category IS NULL THEN 1 ELSE 0 END) Uncategorized " +
    "FROM SkillSynonyms");
