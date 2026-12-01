# Aurora CMS

A small, complete blog / content management system built with **ASP.NET Core 8 MVC**, **EF Core + SQLite**, and **Bootstrap 5**. Dark, glassmorphism, modern-editorial look. No SQL Server, no Docker, no Node — just `dotnet run`.

## Run it

```
dotnet restore
dotnet run
```

Then open the URL printed in the terminal (usually `http://localhost:5000`).

The SQLite database (`aurora.db`) is created automatically and seeded with demo data the **first time you run it**. Delete `aurora.db` any time to reset and reseed from scratch.

## Demo accounts

| Role   | Email                | Password    |
|--------|-----------------------|-------------|
| Admin  | admin@aurora.local     | Admin@123   |
| Author | author@aurora.local    | Author@123  |
| Reader | reader@aurora.local    | Reader@123  |

Twelve more demo accounts (7 authors, 5 readers) are seeded too, all with password `Welcome@123`: rohan, sneha, arjun, priya, dev, neha, vikram (authors) and anaya, rhea, kabir, tanvi, sam (readers), each as name@aurora.local.

On a live server, set an `ADMIN_PASSWORD` environment variable before the first start to replace the default admin password.

You can also sign up a new Reader account from the site.

## Folder structure

```
AuroraCms/
├── AuroraCms.csproj
├── Program.cs                     # app startup, Identity + EF Core wiring, seeding, routes
├── appsettings.json                # SQLite connection string
├── Data/
│   ├── AuroraDbContext.cs          # EF Core DbContext (extends IdentityDbContext)
│   └── DbSeeder.cs                 # roles, demo users, categories, tags, posts, comments
├── Models/
│   ├── Post.cs, Category.cs, Tag.cs, PostTag.cs, Comment.cs, PostStatus.cs
│   ├── ApplicationUser.cs          # extends IdentityUser
│   └── ViewModels/                 # form + page view models
├── Utils/
│   ├── SlugHelper.cs                # title -> url-safe slug
│   └── ContentFormatter.cs         # plain text -> safe HTML (paragraphs, **bold**, *italic*)
├── Controllers/
│   ├── HomeController.cs           # public blog: list, search, category filter, article, comments
│   └── AccountController.cs        # login / register / logout
├── Areas/Admin/
│   ├── Controllers/
│   │   ├── DashboardController.cs  # Admin-only stats
│   │   ├── PostsController.cs      # Admin + Author — CRUD, publish toggle
│   │   ├── CategoriesController.cs # Admin-only
│   │   ├── TagsController.cs       # Admin-only
│   │   └── CommentsController.cs   # Admin-only — approve / reject
│   └── Views/                      # sidebar admin UI for all of the above
├── Views/                          # public site views + shared layout
└── wwwroot/
    ├── css/site.css                 # the whole visual theme
    └── js/site.js                   # sidebar toggle, alert auto-dismiss, bold/italic buttons
```

## Architecture, in short

Single ASP.NET Core MVC project, no class libraries. ASP.NET Core Identity handles
authentication and the three roles (Admin / Author / Reader) via cookie auth. EF Core
talks to a local SQLite file; the schema is created directly from the model on first run
via `EnsureCreatedAsync()` (no migrations needed for a project this size). Post content
is stored as plain text with blank-line paragraphs and `**bold**` / `*italic*` markers,
rendered safely to HTML by a small formatter — this avoids pulling in a JS rich-text
editor dependency while still giving "rich" formatted output. Cover images are optional;
if you don't set one, a post gets a gradient placeholder colored by its category, so the
UI always looks finished even with zero images.

Authorization: `[Authorize(Roles = "...")]` on controllers, with an extra ownership check
in `PostsController` so an Author can only edit/delete/publish their **own** posts, while
Admin can manage everything.

## Feature checklist

- [x] Create / edit / delete / publish-toggle blog posts
- [x] Admin, Author, Reader roles with route-level + ownership authorization
- [x] Rich(ish) content: paragraphs, bold, italic — no external editor dependency
- [x] Categories and tags (tags auto-create from a comma-separated field)
- [x] Search (title/excerpt/content) and category filtering, with pagination
- [x] Comments with moderation queue (new comments start pending, Admin approves/removes)
- [x] Likes — logged-in users can like/unlike a post; count shown everywhere
- [x] Share button — copies the article link to the clipboard
- [x] Verified Author badge — Admin grants it from Admin → Users (like a YouTube
      check mark); it comes bundled with the Author role itself
- [x] Admin → Users page to promote a Reader to a verified Author, or revoke it
- [x] Admin dashboard: total/published/draft posts, total views, pending comments, recent posts
- [x] View counts, cover-image support with automatic gradient fallback
- [x] Auto-created & seeded SQLite database, zero manual setup
- [x] Light, colorful editorial theme (no dark/black background)

## New in this version — Users, Likes, Share, verified badge, light theme

- **Admin → Users**: lists every registered account. Admin clicks "Verify as
  Author" to grant someone the Author role plus a blue checkmark badge that
  shows up next to their name everywhere (post cards, articles, comments,
  admin tables) — the same idea as a platform verified tick. "Revoke" removes
  both.
- **Likes**: any logged-in user can like/unlike an article from the article
  page; the heart count shows on post cards, the featured hero, and the
  article itself.
- **Share**: a "Share" button on the article page copies the article's URL to
  the clipboard with a small toast confirmation — no external service needed.
- **Theme**: switched from the original dark/navy look to a light background
  with colorful gradient accents (the category cover art keeps its vivid
  gradients too) — same layout and components, new palette.

> **If you already ran the app before this update:** delete `aurora.db` in the
> project folder before running `dotnet run` again. The database is created
> once from the current model; it won't pick up the new tables/column
> (Likes, IsVerifiedAuthor) on its own if the old file is still there.

## 2-minute demo flow

1. **Open the homepage** — point out the featured article, the article grid with gradient
   covers, categories sidebar, and popular tags. Use the search box to find "quantum".
2. **Open an article** — show the formatted content, the like button, the Share button
   (click it — link gets copied), tags, related articles, and the approved-comments list.
3. **Log in as `reader@aurora.local`** — like the article (heart fills, count goes up),
   post a new comment, mention it now says "awaiting moderation."
4. **Log in as `admin@aurora.local`** — open the Dashboard: stats cards + recent posts.
   Go to **Comments → Pending** and approve the comment you just posted, then reload the
   article to show it now appears publicly.
5. **Go to Admin → Users** — find the reader account you just used, click "Verify as
   Author" — point out the blue checkmark that now appears next to their name on their
   comment and anywhere else they appear, exactly like a platform verified badge.
6. **Create a post** — Admin → Posts → New Post. Fill in title/excerpt/content, pick a
   category, type a couple of tags, set status to Published, save — it's instantly live
   on the homepage.
7. **Log in as `author@aurora.local`** — go to Posts, show that only their own posts are
   listed (not the Admin's or the ones you just made), to demonstrate role-scoped access.
8. Optionally show **Categories** and **Tags** admin pages — add one, show it appear
   immediately in the post form's dropdown / tag suggestions.
