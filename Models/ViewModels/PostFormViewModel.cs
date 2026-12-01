using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AuroraCms.Models.ViewModels;

public class PostFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Excerpt { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }

    [Required(ErrorMessage = "Pick a category")]
    public int CategoryId { get; set; }

    public string? TagsCsv { get; set; }

    public PostStatus Status { get; set; } = PostStatus.Draft;

    public List<SelectListItem> CategoryOptions { get; set; } = new();
}
