using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class TagsController : Controller
{
    private readonly AuroraDbContext _context;

    public TagsController(AuroraDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tags = await _context.Tags
            .Select(t => new TagRow { Tag = t, PostCount = t.PostTags.Count })
            .OrderBy(t => t.Tag.Name)
            .ToListAsync();

        return View(tags);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Tag name is required.";
            return RedirectToAction(nameof(Index));
        }

        var slug = SlugHelper.GenerateSlug(name);
        if (await _context.Tags.AnyAsync(t => t.Slug == slug))
        {
            TempData["Error"] = "That tag already exists.";
            return RedirectToAction(nameof(Index));
        }

        _context.Tags.Add(new Tag { Name = name.Trim().ToLowerInvariant(), Slug = slug });
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tag added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var tag = await _context.Tags.Include(t => t.PostTags).FirstOrDefaultAsync(t => t.Id == id);
        if (tag == null) return NotFound();

        _context.PostTags.RemoveRange(tag.PostTags);
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tag deleted.";
        return RedirectToAction(nameof(Index));
    }
}

public class TagRow
{
    public Tag Tag { get; set; } = null!;
    public int PostCount { get; set; }
}
