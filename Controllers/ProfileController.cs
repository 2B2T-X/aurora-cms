using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly AuroraDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(AuroraDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // /Profile/Index/{id} — an author's public profile: bio, league, posts, follow button.
    public async Task<IActionResult> Index(string id)
    {
        var profileUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (profileUser == null) return NotFound();

        var posts = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Likes)
            .Where(p => p.AuthorId == id && p.Status == PostStatus.Published)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var currentUserId = _userManager.GetUserId(User);

        var vm = new ProfileViewModel
        {
            ProfileUser = profileUser,
            Posts = posts,
            PublishedCount = posts.Count,
            FollowerCount = await _context.Follows.CountAsync(f => f.FollowingId == id),
            FollowingCount = await _context.Follows.CountAsync(f => f.FollowerId == id),
            IsFollowing = currentUserId != null && await _context.Follows.AnyAsync(f => f.FollowerId == currentUserId && f.FollowingId == id),
            IsOwnProfile = currentUserId == id,
            RoleLabel = await GetRoleLabel(profileUser),
        };

        return View(vm);
    }

    // /Profile/Directory — browse every account on the site (the demo-friendly "many accounts" view).
    public async Task<IActionResult> Directory()
    {
        var users = await _context.Users.OrderBy(u => u.DisplayName).ToListAsync();

        var rows = new List<DirectoryRow>();
        foreach (var user in users)
        {
            rows.Add(new DirectoryRow
            {
                User = user,
                PublishedCount = await _context.Posts.CountAsync(p => p.AuthorId == user.Id && p.Status == PostStatus.Published),
                FollowerCount = await _context.Follows.CountAsync(f => f.FollowingId == user.Id),
                RoleLabel = await GetRoleLabel(user),
            });
        }

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFollow(string id)
    {
        var currentUserId = _userManager.GetUserId(User)!;
        if (currentUserId == id) return RedirectToAction(nameof(Index), new { id });

        var existing = await _context.Follows.FindAsync(currentUserId, id);
        if (existing != null)
        {
            _context.Follows.Remove(existing);
        }
        else
        {
            _context.Follows.Add(new Follow { FollowerId = currentUserId, FollowingId = id });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { id });
    }

    private async Task<string> GetRoleLabel(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, "Admin")) return "Admin";
        if (await _userManager.IsInRoleAsync(user, "Author")) return "Author";
        return "Reader";
    }
}
