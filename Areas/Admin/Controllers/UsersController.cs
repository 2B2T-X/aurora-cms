using AuroraCms.Data;
using AuroraCms.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly AuroraDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(AuroraDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.OrderBy(u => u.DisplayName).ToListAsync();

        var rows = new List<UserRow>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new UserRow
            {
                User = user,
                IsAdmin = roles.Contains("Admin"),
                IsAuthor = roles.Contains("Author"),
                PostCount = await _context.Posts.CountAsync(p => p.AuthorId == user.Id),
            });
        }

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Promote(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "This user is already an Admin.";
            return RedirectToAction(nameof(Index));
        }

        if (!await _userManager.IsInRoleAsync(user, "Author"))
        {
            await _userManager.AddToRoleAsync(user, "Author");
        }

        user.IsVerifiedAuthor = true;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"{user.DisplayName} is now a verified Author.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revoke(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "Can't revoke an Admin's access from here.";
            return RedirectToAction(nameof(Index));
        }

        if (await _userManager.IsInRoleAsync(user, "Author"))
        {
            await _userManager.RemoveFromRoleAsync(user, "Author");
        }

        user.IsVerifiedAuthor = false;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"{user.DisplayName}'s Author access was revoked.";
        return RedirectToAction(nameof(Index));
    }
}

public class UserRow
{
    public ApplicationUser User { get; set; } = null!;
    public bool IsAdmin { get; set; }
    public bool IsAuthor { get; set; }
    public int PostCount { get; set; }
}
