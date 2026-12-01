using AuroraCms.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CommentsController : Controller
{
    private readonly AuroraDbContext _context;

    public CommentsController(AuroraDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string filter = "pending")
    {
        var query = _context.Comments
            .Include(c => c.Post)
            .Include(c => c.Author)
            .AsQueryable();

        query = filter switch
        {
            "approved" => query.Where(c => c.IsApproved),
            "pending" => query.Where(c => !c.IsApproved),
            _ => query,
        };

        var comments = await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        ViewBag.Filter = filter;
        return View(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return NotFound();

        comment.IsApproved = true;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Comment approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return NotFound();

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Comment removed.";
        return RedirectToAction(nameof(Index));
    }
}
