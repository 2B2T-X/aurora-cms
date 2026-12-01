using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AuroraDbContext _context;

    public DashboardController(AuroraDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalPosts = await _context.Posts.CountAsync(),
            PublishedPosts = await _context.Posts.CountAsync(p => p.Status == PostStatus.Published),
            DraftPosts = await _context.Posts.CountAsync(p => p.Status == PostStatus.Draft),
            TotalViews = await _context.Posts.SumAsync(p => p.ViewCount),
            PendingComments = await _context.Comments.CountAsync(c => !c.IsApproved),
            RecentPosts = await _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Author)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync(),
        };

        return View(vm);
    }
}
