using System.ComponentModel.DataAnnotations;

namespace AuroraCms.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
