using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace AuroraCms.Utils;

public static class ContentFormatter
{
    // Converts a simple plain-text body (blank-line separated paragraphs,
    // with **bold** and *italic* tokens) into safe HTML.
    public static HtmlString Format(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new HtmlString(string.Empty);

        var paragraphs = raw.Replace("\r\n", "\n")
                             .Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        var sb = new StringBuilder();
        foreach (var para in paragraphs)
        {
            var lines = para.Trim().Split('\n');

            // A block where every line is a checklist item ("[ ] …" or "[x] …")
            // renders as a to-do list instead of a plain paragraph.
            if (lines.Length > 0 && lines.All(IsChecklistLine))
            {
                sb.Append("<ul class=\"content-checklist\">");
                foreach (var line in lines)
                {
                    var (@checked, text) = ParseChecklistLine(line);
                    var escapedItem = FormatInline(text.Trim());
                    sb.Append("<li class=\"").Append(@checked ? "checked" : "unchecked").Append("\">")
                      .Append("<i class=\"bi ").Append(@checked ? "bi-check-square-fill" : "bi-square").Append("\"></i> ")
                      .Append("<span>").Append(escapedItem).Append("</span></li>");
                }
                sb.Append("</ul>");
                continue;
            }

            var escaped = FormatInline(para.Trim());
            escaped = escaped.Replace("\n", "<br />");
            sb.Append("<p>").Append(escaped).Append("</p>");
        }
        return new HtmlString(sb.ToString());
    }

    private static bool IsChecklistLine(string line) =>
        Regex.IsMatch(line.Trim(), @"^\[( |x|X)\]\s+");

    private static (bool Checked, string Text) ParseChecklistLine(string line)
    {
        var match = Regex.Match(line.Trim(), @"^\[( |x|X)\]\s+(.*)$");
        var isChecked = match.Groups[1].Value.Trim().Equals("x", StringComparison.OrdinalIgnoreCase);
        return (isChecked, match.Groups[2].Value);
    }

    private static string FormatInline(string raw)
    {
        var escaped = System.Net.WebUtility.HtmlEncode(raw);
        escaped = Regex.Replace(escaped, @"\*\*(.+?)\*\*", "<strong>$1</strong>");
        escaped = Regex.Replace(escaped, @"\*(.+?)\*", "<em>$1</em>");
        return escaped;
    }

    public static string Excerpt(string raw, int maxLength = 160)
    {
        var plain = Regex.Replace(raw, @"[*_#>-]", "").Replace("\n", " ").Trim();
        plain = Regex.Replace(plain, @"\s+", " ");
        return plain.Length <= maxLength ? plain : plain[..maxLength].TrimEnd() + "…";
    }
}
