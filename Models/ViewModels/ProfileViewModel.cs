namespace AuroraCms.Models.ViewModels;

public class ProfileViewModel
{
    public ApplicationUser ProfileUser { get; set; } = null!;
    public List<Post> Posts { get; set; } = new();
    public int PublishedCount { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
    public bool IsFollowing { get; set; }
    public bool IsOwnProfile { get; set; }
    public string RoleLabel { get; set; } = "Reader";
}

public class DirectoryRow
{
    public ApplicationUser User { get; set; } = null!;
    public int PublishedCount { get; set; }
    public int FollowerCount { get; set; }
    public string RoleLabel { get; set; } = "Reader";
}
