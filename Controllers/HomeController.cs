using AuroraCms.Data;
using AuroraCms.Models;
using AuroraCms.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Controllers;

public class HomeController : Controller
{
    private readonly AuroraDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private const int PageSize = 6;

    public HomeController(AuroraDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? q, string? category, int page = 1)
    {
        var baseQuery = _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Author)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Include(p => p.Likes)
            .Where(p => p.Status == PostStatus.Published);

        Post? featured = null;
        if (string.IsNullOrWhiteSpace(q) && string.IsNullOrWhiteSpace(category) && page == 1)
        {
            featured = await baseQuery.OrderByDescending(p => p.ViewCount).FirstOrDefaultAsync();
        }

        var query = baseQuery.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p =>
                p.Title.Contains(term) ||
                p.Excerpt.Contains(term) ||
                p.Content.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category.Slug == category);
        }

        if (featured != null)
        {
            query = query.Where(p => p.Id != featured.Id);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

        var totalPublishedPosts = await _context.Posts.CountAsync(p => p.Status == PostStatus.Published);
        var totalAuthors = await _context.Posts
            .Where(p => p.Status == PostStatus.Published)
            .Select(p => p.AuthorId)
            .Distinct()
            .CountAsync();

        var popularTags = await _context.Tags
            .Select(t => new { Tag = t, Count = t.PostTags.Count(pt => pt.Post.Status == PostStatus.Published) })
            .Where(x => x.Count > 0)
            .OrderByDescending(x => x.Count)
            .Take(10)
            .Select(x => x.Tag)
            .ToListAsync();

        var vm = new BlogIndexViewModel
        {
            Featured = featured,
            Posts = posts,
            Categories = categories,
            PopularTags = popularTags,
            SearchTerm = q,
            ActiveCategorySlug = category,
            Page = page,
            TotalPages = totalPages,
            TotalPublishedPosts = totalPublishedPosts,
            TotalAuthors = totalAuthors,
            TotalCategories = categories.Count,
        };

        return View(vm);
    }

    public async Task<IActionResult> Article(string slug)
    {
        var post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Author)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Include(p => p.Comments).ThenInclude(c => c.Author)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (post == null || post.Status != PostStatus.Published)
            return NotFound();

        post.ViewCount++;
        await _context.SaveChangesAsync();

        var related = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Likes)
            .Where(p => p.Status == PostStatus.Published && p.CategoryId == post.CategoryId && p.Id != post.Id)
            .OrderByDescending(p => p.CreatedAt)
            .Take(3)
            .ToListAsync();

        var currentUserId = _userManager.GetUserId(User);

        var vm = new ArticleViewModel
        {
            Post = post,
            ApprovedComments = post.Comments.Where(c => c.IsApproved).OrderBy(c => c.CreatedAt).ToList(),
            RelatedPosts = related,
            IsLikedByCurrentUser = currentUserId != null && post.Likes.Any(l => l.UserId == currentUserId),
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLike(int postId, string slug)
    {
        var post = await _context.Posts.FindAsync(postId);
        if (post == null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        var existing = await _context.PostLikes.FindAsync(postId, userId);

        if (existing != null)
        {
            _context.PostLikes.Remove(existing);
        }
        else
        {
            _context.PostLikes.Add(new PostLike { PostId = postId, UserId = userId });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Article), new { slug });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int postId, string content, string slug)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["CommentError"] = "Comment can't be empty.";
            return RedirectToAction(nameof(Article), new { slug });
        }

        var post = await _context.Posts.FindAsync(postId);
        if (post == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        _context.Comments.Add(new Comment
        {
            PostId = postId,
            AuthorId = user.Id,
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsApproved = false,
        });
        await _context.SaveChangesAsync();

        TempData["CommentSuccess"] = "Thanks! Your comment is awaiting moderation.";
        return RedirectToAction(nameof(Article), new { slug });
    }

    public IActionResult Error() => View();
}
