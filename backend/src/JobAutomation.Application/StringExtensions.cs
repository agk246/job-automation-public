namespace JobAutomation.Application;

internal static class StringExtensions
{
  public static bool ContainsAny(this string source, params string[] values) =>
      values.Any(v => source.Contains(v, StringComparison.OrdinalIgnoreCase));
}
