namespace AuroraCms.Models.ViewModels;

public class ArticleViewModel
{
    public Post Post { get; set; } = null!;
    public List<Comment> ApprovedComments { get; set; } = new();
    public List<Post> RelatedPosts { get; set; } = new();
    public string? NewCommentContent { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}
