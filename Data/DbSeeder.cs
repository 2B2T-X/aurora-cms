using AuroraCms.Models;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AuroraDbContext>();
        await context.Database.EnsureCreatedAsync();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // ---- Roles ----
        string[] roles = { "Admin", "Author", "Reader" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // ---- Demo users ----
        var admin = await CreateUserIfMissing(userManager, "admin@aurora.local", Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "Admin@123", "Aria Sterling", "Admin", "#f59e0b", verified: true,
            bio: "Running the Aurora CMS platform end to end — posts, categories, tags and comment moderation.");
        var author = await CreateUserIfMissing(userManager, "author@aurora.local", "Author@123", "Kai Osei", "Author", "#22d3ee", verified: true,
            bio: "Writes mostly about backend systems, APIs and the occasional opinion on dark mode.");
        var reader = await CreateUserIfMissing(userManager, "reader@aurora.local", "Reader@123", "Maya Chen", "Reader", "#a78bfa", verified: false,
            bio: "Here for the articles — reading, liking, and occasionally jumping in with a post of my own.");

        // ---- Follows (seeded separately so they exist even if post-seeding below is skipped) ----
        if (!await context.Follows.AnyAsync())
        {
            context.Follows.AddRange(
                new Follow { FollowerId = reader.Id, FollowingId = admin.Id },
                new Follow { FollowerId = reader.Id, FollowingId = author.Id },
                new Follow { FollowerId = author.Id, FollowingId = admin.Id }
            );
            await context.SaveChangesAsync();
        }

        if (await context.Posts.AnyAsync())
        {
            await DbSeederExtras.SeedAsync(services); // older databases still get the extra demo data
            return;
        }

        // ---- Categories ----
        var categories = new List<Category>
        {
            new() { Name = "Technology", Slug = "technology", Description = "Software, hardware and the systems that run on them." },
            new() { Name = "Design", Slug = "design", Description = "Interfaces, interaction and the craft of good taste." },
            new() { Name = "Business", Slug = "business", Description = "Strategy, startups and the economics of building things." },
            new() { Name = "Lifestyle", Slug = "lifestyle", Description = "Habits, focus and living well while doing the work." },
            new() { Name = "Science", Slug = "science", Description = "Research, discovery and the ideas shaping tomorrow." },
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        Category Cat(string slug) => categories.First(c => c.Slug == slug);

        // ---- Tags ----
        string[] tagNames = { "dotnet", "ai-ml", "webdev", "career", "productivity", "cloud", "open-source", "ux-design", "startups", "data" };
        var tags = tagNames.Select(t => new Tag { Name = t.Replace('-', ' '), Slug = t }).ToList();
        context.Tags.AddRange(tags);
        await context.SaveChangesAsync();

        Tag Tg(string slug) => tags.First(t => t.Slug == slug);

        // ---- Posts ----
        var now = DateTime.UtcNow;
        var posts = new List<(Post post, string[] tagSlugs)>
        {
            (new Post
            {
                Title = "The Quiet Rise of Edge Computing",
                Excerpt = "While everyone was watching the cloud, computation quietly started moving back to the edge.",
                Content = "For most of the last decade, \"the cloud\" was shorthand for progress. Ship your data to a data center, let someone else worry about the servers, and scale on demand. It worked so well that we stopped questioning it.\n\nBut latency is a stubborn problem. A self-driving car cannot wait 200 milliseconds for a round trip to a data center three states away. A factory sensor cannot pause a safety system while a packet crosses an ocean. So computation is quietly moving back toward where the data is generated: the edge.\n\nEdge computing isn't a rejection of the cloud, it's a division of labor. Heavy training still happens centrally, but inference, filtering and time-critical decisions increasingly happen on-device or one hop away. **The result is a hybrid architecture** that most users will never notice, except that things feel faster.\n\nFor developers, this means rethinking assumptions baked into a decade of cloud-first tutorials: statelessness, retries, and \"just call the API\" stop being safe defaults when the network itself becomes the bottleneck.",
                CategoryId = Cat("technology").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-18),
                UpdatedAt = now.AddDays(-17),
                ViewCount = 842,
            }, new[] { "cloud", "dotnet" }),

            (new Post
            {
                Title = "Why Dark Mode Became a Design Standard",
                Excerpt = "It started as a niche preference for developers. Now it's an expectation baked into every operating system.",
                Content = "Dark mode used to be something you enabled in a terminal, half preference and half personality trait. Today it ships as a first-class setting in every major operating system, and users notice its absence more than its presence.\n\nThe shift wasn't purely aesthetic. OLED screens made dark interfaces genuinely more battery-efficient, and late-night usage patterns made lower brightness a comfort feature rather than a style choice. Designers followed the data.\n\nWhat's interesting is how dark mode changed visual hierarchy itself. *Contrast, not color,* became the primary tool for guiding attention, and the flat, bright cards of the 2010s gave way to soft glows, subtle borders and layered depth.\n\nBuilding a real dark theme, not just an inverted one, means rethinking your whole palette: shadows behave differently, saturated colors need taming, and pure black often looks worse than a deep navy or charcoal.",
                CategoryId = Cat("design").Id,
                AuthorId = author.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-14),
                UpdatedAt = now.AddDays(-14),
                ViewCount = 613,
            }, new[] { "ux-design", "webdev" }),

            (new Post
            {
                Title = "Rethinking the Four-Day Work Week",
                Excerpt = "The pilots are in. The results are more interesting than the headlines suggest.",
                Content = "Every few months, another company announces a four-day work week trial, and the coverage follows a predictable arc: bold headline, cautious optimism, quiet silence six months later. The truth sits somewhere in the data nobody quotes.\n\nMost successful trials didn't simply compress five days of work into four. They forced companies to audit meetings, kill low-value rituals, and get honest about what actually moved the needle. The fourth day off was often a symptom of that audit, not the cause of the productivity gain.\n\nThat distinction matters for anyone trying to copy the model. **Removing a day without removing the busywork** just concentrates the same stress into less time, and burnout doesn't care how many days you worked to get there.\n\nThe more durable lesson might be uncomfortable: most organizations have more slack in their calendars than in their headcount.",
                CategoryId = Cat("business").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-11),
                UpdatedAt = now.AddDays(-11),
                ViewCount = 401,
            }, new[] { "career", "startups" }),

            (new Post
            {
                Title = "Minimalism Isn't About Owning Less",
                Excerpt = "The furniture and the empty shelves were never really the point.",
                Content = "Minimalism got reduced to an aesthetic somewhere along the way: white walls, one plant, a capsule wardrobe photographed in soft light. It photographs beautifully and misses the point almost entirely.\n\nThe actual practice, if you strip away the marketing, is about reducing the number of decisions competing for your attention at any given moment. A closet with ten thoughtful outfits saves a real cognitive cost every single morning, regardless of how it looks on a shelf.\n\nApplied to work, the same idea shows up as fewer open tabs, fewer notification channels, fewer half-finished projects quietly draining focus in the background. *The goal was never emptiness.* It was margin.\n\nOnce you see it that way, a messy desk with one clear priority can be more minimal, in the way that matters, than a spotless one hiding five competing obligations.",
                CategoryId = Cat("lifestyle").Id,
                AuthorId = author.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-9),
                ViewCount = 288,
            }, new[] { "productivity" }),

            (new Post
            {
                Title = "What Large Language Models Actually Learn",
                Excerpt = "Not facts. Not rules. Something stranger, and arguably more useful.",
                Content = "It's tempting to describe a language model as a database with a chat interface, a place where facts are stored and retrieved on demand. That framing breaks down almost immediately under scrutiny, and the real picture is stranger.\n\nWhat these systems build, through nothing more than predicting the next token across enormous volumes of text, is a compressed statistical map of how concepts relate to each other. Grammar, analogy, tone, even rough approximations of reasoning steps emerge as side effects of that compression, not as explicitly programmed rules.\n\nThis explains both their strengths and their most famous weakness. **Fluency and correctness are not the same property**, and a model can produce a grammatically perfect, confidently worded sentence that is simply wrong, because nothing in the training process ever verified truth, only plausibility.\n\nUnderstanding that distinction changes how you should use these tools: as fast, flexible drafting partners that still need a skeptical human checking the seams.",
                CategoryId = Cat("science").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-7),
                UpdatedAt = now.AddDays(-6),
                ViewCount = 1204,
            }, new[] { "ai-ml", "data" }),

            (new Post
            {
                Title = "Building Resilient APIs with .NET 8",
                Excerpt = "Minimal APIs, better defaults, and a few patterns worth stealing for your next project.",
                Content = ".NET 8 quietly shipped one of the more pleasant developer experiences in the framework's history, and a lot of it comes down to defaults rather than headline features. Minimal APIs are fast to write, but the real gains show up once you start layering in resilience.\n\nRetry policies, circuit breakers and timeouts used to require a separate library and a fair amount of ceremony. Now they read almost like configuration: wrap an HttpClient, describe the failure modes you expect, and let the framework handle the retry math instead of hand-rolling it in a try/catch block.\n\nThe pattern worth stealing is treating failure as a first-class case in the API contract itself, returning structured problem details instead of raw exceptions, so a client can distinguish \"try again\" from \"this will never work\" without parsing a stack trace.\n\nNone of this is exotic. *It's mostly discipline*, applied consistently, wrapped in tooling good enough that the discipline stops feeling like extra work.",
                CategoryId = Cat("technology").Id,
                AuthorId = author.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                ViewCount = 967,
            }, new[] { "dotnet", "cloud", "open-source" }),

            (new Post
            {
                Title = "The Psychology Behind Great Onboarding",
                Excerpt = "The first five minutes of a product decide more than the next five months of features.",
                Content = "Most churn doesn't happen because a product lacks features. It happens because a new user hit friction in the first few minutes and quietly closed the tab, long before they discovered the feature that would have made them a customer for years.\n\nGood onboarding isn't a tutorial bolted onto a finished product. It's a deliberate sequence of small wins, each one proving the product's value before asking for more trust, more setup, or more data.\n\nThe psychology behind it borrows heavily from behavioral design: reduce the first decision to almost nothing, celebrate the first success loudly, and delay every optional step until the user already has a reason to stay.",
                CategoryId = Cat("design").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Draft,
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-3),
                ViewCount = 0,
            }, new[] { "ux-design", "career" }),

            (new Post
            {
                Title = "Bootstrapping vs Venture Capital in 2026",
                Excerpt = "The old tradeoffs still apply, but the numbers behind them have quietly shifted.",
                Content = "The bootstrapping-versus-venture debate is old enough to have a script: venture money buys speed at the cost of control, bootstrapping keeps control at the cost of speed. That script is still mostly true, but the numbers underneath it have moved.\n\nCloud infrastructure, open-source tooling and AI-assisted development have collapsed the cost of building a first version far below what it was a decade ago. A team that once needed a seed round just to ship an MVP can now often get there on savings and a few paying customers.\n\nThat doesn't make venture capital obsolete, it makes it more of a deliberate choice than a default one. **Raising money now means you specifically need the speed**, not that you simply need the cash to exist.",
                CategoryId = Cat("business").Id,
                AuthorId = author.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2),
                ViewCount = 355,
            }, new[] { "startups", "career" }),

            (new Post
            {
                Title = "A Slower Morning Routine, Backed by Science",
                Excerpt = "The five-hour-club productivity myths, and what circadian research actually supports.",
                Content = "The internet's version of a perfect morning involves waking at five, a cold plunge, forty-five minutes of exercise and a gratitude journal, all before most people's alarms go off. Circadian research doesn't quite back that up.\n\nWhat the evidence actually supports is more boring and more useful: consistency of wake time matters far more than how early it is, and the first hour of light exposure has an outsized effect on mood and alertness that no supplement replicates.\n\nA slower morning, built around a fixed wake time and early light rather than a rigid checklist, tends to hold up better over months than any five-step routine borrowed from someone else's biology.",
                CategoryId = Cat("lifestyle").Id,
                AuthorId = author.Id,
                Status = PostStatus.Draft,
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1),
                ViewCount = 0,
            }, new[] { "productivity" }),

            (new Post
            {
                Title = "Quantum Computing: Separating Hype from Reality",
                Excerpt = "It won't break your passwords next year. It might reshape chemistry within the decade.",
                Content = "Every quantum computing headline seems to arrive in one of two flavors: imminent apocalypse for encryption, or breathless promise of solving everything from traffic to cancer. Both extremes badly misrepresent where the field actually stands.\n\nCurrent quantum processors are noisy, small, and error-prone enough that most practical algorithms remain theoretical. Breaking modern encryption at scale requires error-corrected qubits several orders of magnitude beyond what exists in any lab today.\n\nWhere the near-term promise is real is narrower and less cinematic: simulating molecular interactions for drug discovery and materials science, problems that are exponentially hard for classical computers but structurally suited to quantum systems.\n\n*The honest timeline* is measured in careful, compounding progress rather than a single breakthrough headline, which makes for worse journalism and better science.",
                CategoryId = Cat("science").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddHours(-20),
                UpdatedAt = now.AddHours(-20),
                ViewCount = 529,
            }, new[] { "data", "ai-ml" }),

            (new Post
            {
                Title = "CSS Grid vs Flexbox: When to Use Which",
                Excerpt = "They're not competitors. They're answering two different questions.",
                Content = "The Grid-versus-Flexbox debate keeps resurfacing on forums as if only one can win, but the confusion mostly comes from asking the wrong question. They were built to solve different layout problems, and most real interfaces need both.\n\nFlexbox thinks in one dimension at a time: a row or a column, distributing space along a single axis. It's the right tool for a navigation bar, a button group, or anything that needs to align and distribute items in a line.\n\nGrid thinks in two dimensions simultaneously, rows and columns together, which makes it the natural choice for page-level layout: a dashboard, a card gallery, or any structure where alignment needs to hold across both axes at once.\n\nThe practical answer, almost every time, is Grid for the page skeleton and Flexbox for the components living inside it.",
                CategoryId = Cat("technology").Id,
                AuthorId = author.Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddHours(-6),
                UpdatedAt = now.AddHours(-6),
                ViewCount = 178,
            }, new[] { "webdev", "open-source" }),

            (new Post
            {
                Title = "The Hidden Cost of Context Switching",
                Excerpt = "Every notification costs more than the ten seconds it takes to read.",
                Content = "The average knowledge worker checks messages every few minutes, and each check carries a cost that has almost nothing to do with the ten seconds it takes to read. The real cost is the runway needed to get back to full focus afterward.\n\nResearch on task switching consistently finds a recovery tax measured in minutes, not seconds, per interruption. Stack enough interruptions into a day and the arithmetic stops looking like multitasking and starts looking like never quite arriving anywhere.\n\nThe fix isn't heroic willpower, it's environment design: batching notifications, protecting blocks of uninterrupted time, and treating deep work as a scheduled meeting rather than something that happens in the gaps.",
                CategoryId = Cat("business").Id,
                AuthorId = admin.Id,
                Status = PostStatus.Draft,
                CreatedAt = now.AddHours(-2),
                UpdatedAt = now.AddHours(-2),
                ViewCount = 0,
            }, new[] { "productivity", "career" }),
        };

        foreach (var (post, tagSlugs) in posts)
        {
            post.Slug = SlugHelper.GenerateSlug(post.Title);
            foreach (var slug in tagSlugs)
                post.PostTags.Add(new PostTag { Tag = Tg(slug) });
        }

        context.Posts.AddRange(posts.Select(p => p.post));
        await context.SaveChangesAsync();

        // ---- Comments ----
        Post PostByTitle(string title) => posts.First(p => p.post.Title == title).post;

        var comments = new List<Comment>
        {
            new() { Post = PostByTitle("The Quiet Rise of Edge Computing"), Author = reader, Content = "This finally explains why my smart home hub responds faster than the app that's supposedly 'in the cloud'.", CreatedAt = now.AddDays(-16), IsApproved = true },
            new() { Post = PostByTitle("The Quiet Rise of Edge Computing"), Author = author, Content = "Good point on retries — assuming a network is reliable is the bug that keeps shipping.", CreatedAt = now.AddDays(-15), IsApproved = true },
            new() { Post = PostByTitle("Why Dark Mode Became a Design Standard"), Author = reader, Content = "Switched my side project to dark-first and the shadows genuinely needed a whole different approach, exactly like this says.", CreatedAt = now.AddDays(-13), IsApproved = true },
            new() { Post = PostByTitle("Why Dark Mode Became a Design Standard"), Author = admin, Content = "Curious what your take is on pure black OLED themes vs a softer charcoal — we went back and forth on this a lot.", CreatedAt = now.AddDays(-12), IsApproved = true },
            new() { Post = PostByTitle("Rethinking the Four-Day Work Week"), Author = reader, Content = "The 'slack in the calendar, not the headcount' line is going straight into my next retro.", CreatedAt = now.AddDays(-10), IsApproved = true },
            new() { Post = PostByTitle("Minimalism Isn't About Owning Less"), Author = reader, Content = "Never thought about a messy desk with one clear priority being more 'minimal' than a clean one hiding five obligations. Reframed something for me.", CreatedAt = now.AddDays(-8), IsApproved = true },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), Author = reader, Content = "The fluency-vs-correctness distinction should be printed on every AI product's landing page honestly.", CreatedAt = now.AddDays(-6), IsApproved = true },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), Author = author, Content = "Solid explainer. Would love a follow-up on how fine-tuning changes this picture.", CreatedAt = now.AddDays(-5), IsApproved = true },
            new() { Post = PostByTitle("Building Resilient APIs with .NET 8"), Author = reader, Content = "The problem-details-over-raw-exceptions point is underrated, saved us a painful debugging session last sprint.", CreatedAt = now.AddDays(-4), IsApproved = true },
            new() { Post = PostByTitle("Bootstrapping vs Venture Capital in 2026"), Author = reader, Content = "Appreciate a take on this that isn't just 'bootstrapping is morally superior'. Refreshingly balanced.", CreatedAt = now.AddDays(-1), IsApproved = true },
            new() { Post = PostByTitle("Quantum Computing: Separating Hype from Reality"), Author = reader, Content = "Been waiting for an article that doesn't say 'this breaks all encryption tomorrow'. Thank you.", CreatedAt = now.AddHours(-18), IsApproved = true },
            new() { Post = PostByTitle("CSS Grid vs Flexbox: When to Use Which"), Author = reader, Content = "\"Grid for the skeleton, flexbox for what's inside it\" — the cleanest one-line rule I've seen for this.", CreatedAt = now.AddHours(-5), IsApproved = true },
            // Pending (not yet moderated) — good for demoing the moderation queue
            new() { Post = PostByTitle("The Quiet Rise of Edge Computing"), Author = reader, Content = "Do you think this trend reverses once 6G rollout is further along, or does edge stay relevant regardless?", CreatedAt = now.AddHours(-10), IsApproved = false },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), Author = reader, Content = "Would this article's argument change at all for multimodal models, or does the same logic hold?", CreatedAt = now.AddHours(-4), IsApproved = false },
            new() { Post = PostByTitle("Building Resilient APIs with .NET 8"), Author = reader, Content = "Any recommended reading on circuit breaker thresholds for high-traffic APIs specifically?", CreatedAt = now.AddHours(-1), IsApproved = false },
        };

        context.Comments.AddRange(comments);
        await context.SaveChangesAsync();

        // ---- Likes ----
        var likes = new List<PostLike>
        {
            new() { Post = PostByTitle("The Quiet Rise of Edge Computing"), User = reader },
            new() { Post = PostByTitle("The Quiet Rise of Edge Computing"), User = author },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), User = reader },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), User = admin },
            new() { Post = PostByTitle("What Large Language Models Actually Learn"), User = author },
            new() { Post = PostByTitle("Why Dark Mode Became a Design Standard"), User = reader },
            new() { Post = PostByTitle("Building Resilient APIs with .NET 8"), User = reader },
            new() { Post = PostByTitle("Building Resilient APIs with .NET 8"), User = admin },
            new() { Post = PostByTitle("Quantum Computing: Separating Hype from Reality"), User = reader },
        };
        context.PostLikes.AddRange(likes);
        await context.SaveChangesAsync();

        await DbSeederExtras.SeedAsync(services);
    }

    private static async Task<ApplicationUser> CreateUserIfMissing(
        UserManager<ApplicationUser> userManager, string email, string password, string displayName, string role, string avatarColor, bool verified = false, string? bio = null)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return existing;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName,
            AvatarColor = avatarColor,
            IsVerifiedAuthor = verified,
            Bio = bio,
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to seed user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
