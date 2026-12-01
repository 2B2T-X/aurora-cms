namespace AuroraCms.Models.ViewModels;

public class BlogIndexViewModel
{
    public Post? Featured { get; set; }
    public List<Post> Posts { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Tag> PopularTags { get; set; } = new();

    public string? SearchTerm { get; set; }
    public string? ActiveCategorySlug { get; set; }

    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;

    public int TotalPublishedPosts { get; set; }
    public int TotalAuthors { get; set; }
    public int TotalCategories { get; set; }
}
