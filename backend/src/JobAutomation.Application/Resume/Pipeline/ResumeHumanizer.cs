using System.Text.RegularExpressions;

namespace JobAutomation.Application.Resume.Pipeline;

public static class ResumeHumanizer
{
  public static string Process(string resumeText)
  {
    if (string.IsNullOrWhiteSpace(resumeText))
      return resumeText;

    var text = resumeText;

    text = RemoveAIStyleBuzzwords(text);

    text = ReduceVerbRepetition(text);

    text = NormalizeConfidenceTone(text);

    text = ImproveSentenceFlow(text);

    text = ReduceKeywordStuffing(text);

    return text;
  }

  // removes obvious AI sounding buzzwords
  private static string RemoveAIStyleBuzzwords(string text)
  {
    var replacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
      ["leveraged"] = "used",
      ["utilized"] = "used",
      ["cutting-edge"] = "",
      ["innovative solution"] = "solution",
      ["synergy"] = "",
      ["highly motivated"] = "motivated",
      ["results-driven professional"] = "software engineer",
      ["proven track record"] = "experience",
      ["dynamic professional"] = "engineer",
      ["visionary"] = "",
      ["world-class"] = "",
      ["best-in-class"] = "",
      ["thought leader"] = "engineer",
      ["go-getter"] = "engineer"
    };

    foreach (var item in replacements)
    {
      text = Regex.Replace(
          text,
          $@"\b{Regex.Escape(item.Key)}\b",
          item.Value,
          RegexOptions.IgnoreCase);
    }

    return text;
  }

  // prevents repeated "Designed Developed Implemented"
  private static string ReduceVerbRepetition(string text)
  {
    var verbMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
      ["Designed"] =
        [
            "Built",
                "Created",
                "Implemented"
        ],

      ["Developed"] =
        [
            "Built",
                "Implemented",
                "Worked on"
        ],

      ["Implemented"] =
        [
            "Built",
                "Applied",
                "Integrated"
        ]
    };

    foreach (var entry in verbMap)
    {
      var matches =
          Regex.Matches(
              text,
              $@"\b{entry.Key}\b");

      if (matches.Count > 2)
      {
        var replacements =
            entry.Value;

        var index = 0;

        text = Regex.Replace(
            text,
            $@"\b{entry.Key}\b",
            _ =>
            {
              var replacement =
                          replacements[
                              index %
                              replacements.Length];

              index++;

              return replacement;
            });
      }
    }

    return text;
  }

  // reduces unrealistic confidence tone
  private static string NormalizeConfidenceTone(string text)
  {
    var toneFixes =
        new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase)
        {
          ["expert in"] = "experienced with",
          ["highly skilled in"] = "experienced with",
          ["mastered"] = "worked with",
          ["extensive expertise in"] = "experience with",
          ["deep expertise"] = "strong experience"
        };

    foreach (var pair in toneFixes)
    {
      text =
          Regex.Replace(
              text,
              pair.Key,
              pair.Value,
              RegexOptions.IgnoreCase);
    }

    return text;
  }

  // improves sentence readability
  private static string ImproveSentenceFlow(string text)
  {
    text =
        Regex.Replace(
            text,
            @"\s{2,}",
            " ");

    text =
        Regex.Replace(
            text,
            @"\.\.",
            ".");

    text =
        Regex.Replace(
            text,
            @" ,",
            ",");

    return text;
  }

  // avoids obvious keyword stuffing
  private static string ReduceKeywordStuffing(string text)
  {
    var repeatedWords =
        Regex.Matches(
            text,
            @"\b(\w+)\b(\s+\1\b){2,}",
            RegexOptions.IgnoreCase);

    foreach (Match match in repeatedWords)
    {
      var word =
          match.Groups[1].Value;

      text =
          Regex.Replace(
              text,
              $@"\b{word}\b(\s+{word}\b)+",
              word,
              RegexOptions.IgnoreCase);
    }

    return text;
  }
}
