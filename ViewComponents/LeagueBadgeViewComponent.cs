using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.ViewComponents;

// Reusable "league" badge — drop it next to an author's name anywhere with:
//   @await Component.InvokeAsync("LeagueBadge", new { userId = post.AuthorId })
public class LeagueBadgeViewComponent : ViewComponent
{
    private readonly AuroraDbContext _context;

    public LeagueBadgeViewComponent(AuroraDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(string? userId, bool small = false)
    {
        if (string.IsNullOrEmpty(userId))
            return Content(string.Empty);

        var publishedCount = await _context.Posts
            .CountAsync(p => p.AuthorId == userId && p.Status == PostStatus.Published);

        var league = AuthorLeague.GetLeague(publishedCount);

        ViewBag.Small = small;
        ViewBag.PublishedCount = publishedCount;
        return View(league);
    }
}
