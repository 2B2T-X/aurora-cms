using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly AuroraDbContext _context;

    public CategoriesController(AuroraDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Select(c => new CategoryRow
            {
                Category = c,
                PostCount = c.Posts.Count,
            })
            .OrderBy(c => c.Category.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Index));
        }

        var slug = SlugHelper.GenerateSlug(name);
        if (await _context.Categories.AnyAsync(c => c.Slug == slug))
        {
            TempData["Error"] = "A category with that name already exists.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Add(new Category { Name = name.Trim(), Slug = slug, Description = description });
        await _context.SaveChangesAsync();
        TempData["Success"] = "Category added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.Include(c => c.Posts).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        if (category.Posts.Any())
        {
            TempData["Error"] = $"Can't delete '{category.Name}' — it still has {category.Posts.Count} post(s). Reassign or delete them first.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}

public class CategoryRow
{
    public Category Category { get; set; } = null!;
    public int PostCount { get; set; }
}
