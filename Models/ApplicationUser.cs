using Microsoft.AspNetCore.Identity;

namespace AuroraCms.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string AvatarColor { get; set; } = "#6366f1";

    // Set by an Admin — shows a verified checkmark next to the author's name,
    // and (together with the Author role) unlocks posting/editing rights.
    public bool IsVerifiedAuthor { get; set; } = false;

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
}
