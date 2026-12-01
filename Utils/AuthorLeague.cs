namespace AuroraCms.Utils;

// Posting-frequency "league" shown as a small badge next to an author's name.
// Purely a fun progress/engagement signal — never gates any functionality.
public class League
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-circle";
    public string ColorStart { get; set; } = "#94a3b8";
    public string ColorEnd { get; set; } = "#64748b";
}

public static class AuthorLeague
{
    // Ordered low -> high. MinPosts is the published-post count needed to reach that league.
    private static readonly (int MinPosts, League League)[] Tiers = new (int, League)[]
    {
        (0,  new League { Name = "Amateur",  Icon = "bi-circle",          ColorStart = "#94a3b8", ColorEnd = "#64748b" }),
        (1,  new League { Name = "Bronze",   Icon = "bi-shield-fill",     ColorStart = "#b45309", ColorEnd = "#92400e" }),
        (3,  new League { Name = "Silver",   Icon = "bi-shield-fill",     ColorStart = "#94a3b8", ColorEnd = "#475569" }),
        (5,  new League { Name = "Gold",     Icon = "bi-award-fill",      ColorStart = "#f59e0b", ColorEnd = "#b45309" }),
        (7,  new League { Name = "Platinum", Icon = "bi-award-fill",      ColorStart = "#0ea5e9", ColorEnd = "#0369a1" }),
        (10, new League { Name = "Diamond",  Icon = "bi-gem",             ColorStart = "#22d3ee", ColorEnd = "#0e7490" }),
        (15, new League { Name = "Ruby",     Icon = "bi-gem",             ColorStart = "#e11d48", ColorEnd = "#9f1239" }),
        (25, new League { Name = "Master",   Icon = "bi-trophy-fill",     ColorStart = "#8b5cf6", ColorEnd = "#5b21b6" }),
        (40, new League { Name = "Elite",    Icon = "bi-trophy-fill",     ColorStart = "#065f46", ColorEnd = "#047857" }),
    };

    public static League GetLeague(int publishedPostCount)
    {
        var result = Tiers[0].League;
        foreach (var (minPosts, league) in Tiers)
        {
            if (publishedPostCount >= minPosts) result = league;
            else break;
        }
        return result;
    }
}
