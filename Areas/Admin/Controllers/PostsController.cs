using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Models.ViewModels;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class PostsController : Controller
{
    private readonly AuroraDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PostsController(AuroraDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private bool IsAdmin => User.IsInRole("Admin");

    public async Task<IActionResult> Index()
    {
        var query = _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Author)
            .AsQueryable();

        if (!IsAdmin)
        {
            var userId = _userManager.GetUserId(User);
            query = query.Where(p => p.AuthorId == userId);
        }

        var posts = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return View(posts);
    }

    public IActionResult ChooseTemplate()
    {
        return View(PostTemplates.All);
    }

    public async Task<IActionResult> Create(string? template)
    {
        var vm = new PostFormViewModel { CategoryOptions = await GetCategoryOptions() };

        var picked = PostTemplates.Find(template);
        if (picked != null)
        {
            vm.Title = picked.Title;
            vm.Excerpt = picked.Excerpt;
            vm.Content = picked.Content;
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PostFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.CategoryOptions = await GetCategoryOptions();
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;
        var slug = await GenerateUniqueSlug(model.Title);

        var post = new Post
        {
            Title = model.Title,
            Slug = slug,
            Excerpt = model.Excerpt,
            Content = model.Content,
            CoverImageUrl = string.IsNullOrWhiteSpace(model.CoverImageUrl) ? null : model.CoverImageUrl,
            CategoryId = model.CategoryId,
            AuthorId = userId,
            Status = model.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        AttachTags(post, model.TagsCsv);

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Post created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var post = await _context.Posts
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();
        if (!IsAdmin && post.AuthorId != _userManager.GetUserId(User)) return Forbid();

        var vm = new PostFormViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Excerpt = post.Excerpt,
            Content = post.Content,
            CoverImageUrl = post.CoverImageUrl,
            CategoryId = post.CategoryId,
            TagsCsv = string.Join(", ", post.PostTags.Select(pt => pt.Tag.Name)),
            Status = post.Status,
            CategoryOptions = await GetCategoryOptions(),
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PostFormViewModel model)
    {
        var post = await _context.Posts
            .Include(p => p.PostTags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();
        if (!IsAdmin && post.AuthorId != _userManager.GetUserId(User)) return Forbid();

        if (!ModelState.IsValid)
        {
            model.CategoryOptions = await GetCategoryOptions();
            return View(model);
        }

        post.Title = model.Title;
        post.Excerpt = model.Excerpt;
        post.Content = model.Content;
        post.CoverImageUrl = string.IsNullOrWhiteSpace(model.CoverImageUrl) ? null : model.CoverImageUrl;
        post.CategoryId = model.CategoryId;
        post.Status = model.Status;
        post.UpdatedAt = DateTime.UtcNow;

        _context.PostTags.RemoveRange(post.PostTags);
        post.PostTags.Clear();
        AttachTags(post, model.TagsCsv);

        await _context.SaveChangesAsync();
        TempData["Success"] = "Post updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return NotFound();
        if (!IsAdmin && post.AuthorId != _userManager.GetUserId(User)) return Forbid();

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Post deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublish(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return NotFound();
        if (!IsAdmin && post.AuthorId != _userManager.GetUserId(User)) return Forbid();

        post.Status = post.Status == PostStatus.Published ? PostStatus.Draft : PostStatus.Published;
        post.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private void AttachTags(Post post, string? tagsCsv)
    {
        if (string.IsNullOrWhiteSpace(tagsCsv)) return;

        var names = tagsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(n => n.ToLowerInvariant())
            .Distinct();

        foreach (var name in names)
        {
            var slug = SlugHelper.GenerateSlug(name);
            var tag = _context.Tags.Local.FirstOrDefault(t => t.Slug == slug)
                      ?? _context.Tags.FirstOrDefault(t => t.Slug == slug);

            if (tag == null)
            {
                tag = new Tag { Name = name, Slug = slug };
                _context.Tags.Add(tag);
            }

            post.PostTags.Add(new PostTag { Tag = tag });
        }
    }

    private async Task<string> GenerateUniqueSlug(string title)
    {
        var baseSlug = SlugHelper.GenerateSlug(title);
        var slug = baseSlug;
        var i = 1;
        while (await _context.Posts.AnyAsync(p => p.Slug == slug))
        {
            slug = $"{baseSlug}-{++i}";
        }
        return slug;
    }

    private async Task<List<SelectListItem>> GetCategoryOptions()
    {
        return await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
    }
}
