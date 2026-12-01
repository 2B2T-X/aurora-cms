namespace AuroraCms.Models;

// A follows B. Composite key (FollowerId, FollowingId) configured in AuroraDbContext.
public class Follow
{
    public string FollowerId { get; set; } = string.Empty;
    public string FollowingId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
