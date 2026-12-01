namespace AuroraCms.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalPosts { get; set; }
    public int PublishedPosts { get; set; }
    public int DraftPosts { get; set; }
    public int TotalViews { get; set; }
    public int PendingComments { get; set; }
    public List<Post> RecentPosts { get; set; } = new();
}
