using AuroraCms.Models;
using AuroraCms.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuroraCms.Data;

public static class DbSeederExtras
{
    private const string Pw = "Welcome@123";

    private record U(string Key, string Name, string Role, string Color, bool Verified, string Bio);
    private record P(string Author, string Cat, string Title, string Excerpt, string Content, string Tags, int DaysAgo, int Views);

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AuroraDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        if (await userManager.FindByEmailAsync("rohan@aurora.local") != null) return;
        if (!await context.Categories.AnyAsync()) return;

        var us = new List<U>
        {
            new("rohan", "Rohan Mehta", "Author", "#3b82f6", true, "Backend developer. .NET, databases and the occasional rant about unnecessary microservices."),
            new("sneha", "Sneha Iyer", "Author", "#d946ef", true, "UI designer who thinks spacing is a personality trait."),
            new("arjun", "Arjun Nair", "Author", "#ef4444", true, "ML student. Explains hard ideas with easy words, or tries to."),
            new("priya", "Priya Sharma", "Author", "#f472b6", false, "Writing about habits, routines and small changes that stick."),
            new("dev", "Dev Malhotra", "Author", "#22c55e", true, "Ex-startup operator. Writes about building teams and shipping products."),
            new("neha", "Neha Kapoor", "Author", "#fb923c", false, "Final-year student sharing study systems and slow-living experiments."),
            new("vikram", "Vikram Rao", "Author", "#14b8a6", false, "Student founder. Learning business the expensive way so you can learn it the cheap way."),
            new("anaya", "Anaya Verma", "Reader", "#a78bfa", false, "Reader. Collects good articles and better opinions."),
            new("rhea", "Rhea Das", "Reader", "#f59e0b", false, "Design student, always reading."),
            new("kabir", "Kabir Singh", "Reader", "#06b6d4", false, "Learning to code, one tutorial at a time."),
            new("tanvi", "Tanvi Joshi", "Reader", "#ec4899", false, "Here for the science posts."),
            new("sam", "Sam Fernandes", "Reader", "#84cc16", false, "Reader and occasional commenter."),
        };

        var users = new Dictionary<string, ApplicationUser>();
        foreach (var u in us)
        {
            var user = new ApplicationUser
            {
                UserName = u.Key + "@aurora.local",
                Email = u.Key + "@aurora.local",
                EmailConfirmed = true,
                DisplayName = u.Name,
                AvatarColor = u.Color,
                IsVerifiedAuthor = u.Verified,
                Bio = u.Bio,
            };
            var res = await userManager.CreateAsync(user, Pw);
            if (!res.Succeeded)
                throw new InvalidOperationException("Seed failed for " + u.Key + ": " + string.Join(", ", res.Errors.Select(e => e.Description)));
            await userManager.AddToRoleAsync(user, u.Role);
            users[u.Key] = user;
        }

        var cats = await context.Categories.ToDictionaryAsync(c => c.Slug);
        var tagMap = await context.Tags.ToDictionaryAsync(t => t.Slug);
        var now = DateTime.UtcNow;

        var data = Posts();
        var created = new List<Post>();
        foreach (var p in data)
        {
            var post = new Post
            {
                Title = p.Title,
                Slug = SlugHelper.GenerateSlug(p.Title),
                Excerpt = p.Excerpt,
                Content = p.Content,
                CategoryId = cats[p.Cat].Id,
                AuthorId = users[p.Author].Id,
                Status = PostStatus.Published,
                CreatedAt = now.AddDays(-p.DaysAgo).AddHours(-(p.Title.Length % 9)),
                UpdatedAt = now.AddDays(-p.DaysAgo),
                ViewCount = p.Views,
            };
            foreach (var t in p.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries))
                if (tagMap.TryGetValue(t.Trim(), out var tag)) post.PostTags.Add(new PostTag { Tag = tag });
            created.Add(post);
        }
        context.Posts.AddRange(created);
        await context.SaveChangesAsync();

        var rnd = new Random(42);

        // ---- Comments (mostly approved, a few pending) ----
        string[] readers = { "anaya", "rhea", "kabir", "tanvi", "sam" };
        string[] lines =
        {
            "This made something click for me that three tutorials did not.",
            "Bookmarked. Sending this to my project team right now.",
            "Short, clear and useful. More like this please.",
            "I disagree with one point, but the argument is well made.",
            "Needed this today, thank you for writing it.",
            "The examples were what sold it for me.",
            "Great read. Would love a follow-up going deeper.",
            "Honestly the best explanation of this I have seen.",
        };
        var comments = new List<Comment>();
        for (int i = 0; i < created.Count; i++)
        {
            var count = rnd.Next(1, 4);
            for (int c = 0; c < count; c++)
            {
                comments.Add(new Comment
                {
                    Post = created[i],
                    Author = users[readers[rnd.Next(readers.Length)]],
                    Content = lines[rnd.Next(lines.Length)],
                    CreatedAt = created[i].CreatedAt.AddHours(rnd.Next(2, 60)),
                    IsApproved = !(i % 9 == 4 && c == 0),
                });
            }
        }
        context.Comments.AddRange(comments);
        await context.SaveChangesAsync();

        // ---- Likes ----
        var likeSeen = new HashSet<(int, string)>();
        var likes = new List<PostLike>();
        foreach (var post in created)
        {
            var n = rnd.Next(1, 6);
            for (int i = 0; i < n; i++)
            {
                var key = readers[rnd.Next(readers.Length)];
                if (!likeSeen.Add((post.Id, users[key].Id))) continue;
                likes.Add(new PostLike { Post = post, User = users[key] });
            }
        }
        context.PostLikes.AddRange(likes);
        await context.SaveChangesAsync();

        // ---- Follows ----
        string[] authorKeys = { "rohan", "sneha", "arjun", "priya", "dev", "neha", "vikram" };
        var followSeen = new HashSet<(string, string)>();
        var follows = new List<Follow>();
        void F(string a, string b)
        {
            if (a == b || !followSeen.Add((a, b))) return;
            follows.Add(new Follow { FollowerId = a, FollowingId = b });
        }
        foreach (var r in readers)
            foreach (var a in authorKeys.OrderBy(_ => rnd.Next()).Take(rnd.Next(2, 6)))
                F(users[r].Id, users[a].Id);
        foreach (var a in authorKeys)
            foreach (var b in authorKeys.OrderBy(_ => rnd.Next()).Take(2))
                F(users[a].Id, users[b].Id);
        // popular accounts
        foreach (var r in readers) F(users[r].Id, users["dev"].Id);
        foreach (var r in readers.Take(4)) F(users[r].Id, users["arjun"].Id);

        var existing = await context.Follows.Select(f => new { f.FollowerId, f.FollowingId }).ToListAsync();
        foreach (var e in existing) followSeen.Add((e.FollowerId, e.FollowingId));
        follows = follows.Where(f => !existing.Any(e => e.FollowerId == f.FollowerId && e.FollowingId == f.FollowingId)).ToList();
        context.Follows.AddRange(follows);
        await context.SaveChangesAsync();
    }

    private static List<P> Posts() => new()
    {
        // ---------- Dev (10) ----------
        new("dev", "business", "Why Most Startups Die of Indigestion, Not Starvation",
            "Running out of money is the symptom. Doing too many things at once is usually the cause.",
            "Ask a founder why their company failed and you will hear about funding, timing or competition. Look closer and a quieter pattern appears: the team tried to build five products at once.\n\nFocus is not a motivational poster. It is a **budget decision**. Every feature you add is a feature you must maintain, explain and support, and a small team has a very small budget for all three.\n\nThe fix is boring and effective. Pick the one problem your best customers already pay you to solve, and say no to everything that does not make that one thing better.",
            "startups,career", 29, 910),
        new("dev", "business", "Pricing Is a Product Decision",
            "Price is not a number you add at the end. It is the loudest message your product sends.",
            "Many early teams treat pricing as an afterthought: look at a competitor, subtract ten percent, ship. But price decides who your customers are, what they expect and how much support they will demand.\n\nA low price attracts people who compare you to free alternatives. A higher price attracts people who care about outcomes. *Neither is wrong,* but they are two completely different businesses.\n\nTest pricing the way you test features. Change it for new customers only, watch who signs up, and listen to who complains. The complaints tell you more than the spreadsheets.",
            "startups,data", 27, 540),
        new("dev", "technology", "The Case for Boring Technology",
            "Your users do not care what is under the hood. They care that it works on Monday morning.",
            "Every team has a moment where someone suggests rewriting the stack in the framework that launched last month. It sounds exciting and it is almost always a trap.\n\nBoring technology has a hidden superpower: its failure modes are **already documented**. When something breaks at two in the morning, you want a problem that thousands of people have already solved and written about.\n\nSpend your innovation budget on the product, not the plumbing. Pick the proven database, the proven framework and the proven hosting, then save your creativity for the part customers actually see.",
            "dotnet,cloud,open-source", 25, 880),
        new("dev", "business", "How to Run a Meeting That Ends Early",
            "A meeting without an agenda is a conversation with a calendar invite.",
            "The best meeting I ever attended lasted eleven minutes. It had one question, one decision-maker and one document everyone read beforehand.\n\nStart by asking whether the meeting should exist at all. If the goal is sharing information, write it down. If the goal is making a decision, invite only the people who can make or block it.\n\nEnd with owners and dates for every action. *A meeting that ends without them has just been a very expensive chat.*",
            "productivity,career", 24, 420),
        new("dev", "business", "Hiring Your First Engineer",
            "The first technical hire shapes the culture more than any handbook you will ever write.",
            "Your first engineer will make hundreds of small decisions you never see: naming things, writing tests, choosing shortcuts. Those habits become the company's habits.\n\nLook for people who can explain a hard idea simply, who ask why before how, and who are honest about what they do not know. Raw speed matters less than **judgment**.\n\nGive them a real problem in the interview, not a puzzle. Watch how they ask questions, because that is the job.",
            "startups,career", 22, 365),
        new("dev", "technology", "Technical Debt Is Just a Loan",
            "Debt is not bad. Debt you forgot about is bad.",
            "Engineers talk about technical debt as if it were a moral failure. A better comparison is a loan: borrowing speed now in exchange for slower work later.\n\nA good loan has a clear purpose, a known interest rate and a repayment plan. A shortcut taken to hit a launch date is a fine loan. A shortcut nobody wrote down is a **hidden** one, and hidden loans always come due at the worst time.\n\nKeep a visible list of shortcuts, review it every month and pay the most expensive ones first.",
            "dotnet,webdev", 20, 705),
        new("dev", "technology", "What a Good Postmortem Looks Like",
            "The goal is not to find who broke it. The goal is to make sure nobody can break it that way again.",
            "A postmortem is a written story of an incident: what happened, why it was possible and what changes now. The tone matters more than the template.\n\nBlame makes people hide information, and hidden information is exactly what you need. Ask how the system allowed the mistake instead of who made it.\n\nEvery postmortem should end with a short list of fixes, each with an owner and a date. *Lessons nobody owns are just stories.*",
            "career,cloud", 18, 612),
        new("dev", "business", "Build, Buy or Borrow: A Decision Guide",
            "Three questions that settle most make-or-buy debates in under ten minutes.",
            "Teams burn weeks debating whether to build a tool or buy it. Three questions usually settle it.\n\nFirst, is it core to what makes you different? If yes, build it. Second, does a mature option already exist? If yes, buy it. Third, can you borrow an open-source version and adapt it?\n\nWhatever you choose, write down why. Six months later, when someone asks, you will have an answer instead of an argument.",
            "startups,open-source", 16, 330),
        new("dev", "business", "Remote Teams and the Myth of Overcommunication",
            "More messages do not mean more clarity. Better writing does.",
            "Advice for remote teams often boils down to: communicate more. In practice that means more channels, more pings and more noise.\n\nWhat actually helps is **writing well**. A clear message with context, a decision needed and a deadline saves ten follow-up questions.\n\nTreat chat as a place for quick questions and documents as the place for decisions. Your future teammates will thank you.",
            "productivity,career", 13, 298),
        new("dev", "business", "The Launch Day Checklist",
            "Everything to confirm before you tell the world your product exists.",
            "Launch days are chaotic, so decide the boring things in advance. Here is the list we run through every time.\n\n[x] Sign-up flow tested on a clean browser\n[x] Password reset email arrives within a minute\n[x] Error pages show a friendly message\n[ ] Monitoring and alerts switched on\n[ ] Backup of the database taken\n[ ] Support email checked by two people\n[ ] Announcement post scheduled\n\nTick everything, then go and drink some water. You have earned it.",
            "startups,productivity", 9, 805),

        // ---------- Arjun (7) ----------
        new("arjun", "science", "How Neural Networks Learn: Gradient Descent Explained Simply",
            "Imagine walking down a foggy hill, one careful step at a time. That is training.",
            "A neural network starts out knowing nothing. It makes a guess, checks how wrong it was and then adjusts its internal numbers to be a little less wrong next time.\n\nPicture a hiker in thick fog who can only feel the slope under their feet. They step downhill, feel the slope again and repeat. That is **gradient descent**: following the slope of the error until you reach a valley.\n\nThe size of each step is the learning rate. Too big and you overshoot, too small and you never arrive. Most of the craft in machine learning is tuning that one humble number.",
            "ai-ml,data", 28, 1320),
        new("arjun", "technology", "The Surprising Math Behind Recommendation Engines",
            "Netflix does not know you. It knows people who behave like you.",
            "When a streaming service suggests a show, it is not reading your mind. It is comparing your history with millions of other viewers and finding your closest neighbours.\n\nThe core idea is **matrix factorisation**: compress a giant table of who watched what into a small set of hidden tastes, like fast-paced or dark humour, then match people and shows on those tastes.\n\nThe beauty is that nobody labels the tastes. The model discovers them on its own, and sometimes they are stranger than any genre name.",
            "ai-ml,data", 26, 970),
        new("arjun", "science", "CRISPR in Plain English",
            "A search-and-replace tool for DNA, and why scientists are both excited and careful.",
            "Think of DNA as an enormous instruction manual. CRISPR is like a find-and-replace feature: a guide molecule finds one exact phrase and a protein snips it out.\n\nThat precision is why it won a Nobel Prize. Doctors are already testing it for blood disorders, where fixing one faulty phrase can change a life.\n\nThe careful part is **who decides** what gets edited. Fixing a disease is one thing, changing traits is another, and the rules are still being written.",
            "data", 23, 745),
        new("arjun", "science", "Why Your Phone Battery Degrades",
            "It is not a conspiracy. It is chemistry, and you can slow it down.",
            "Inside your phone, lithium ions travel between two layers every time you charge and discharge. Each trip causes tiny, permanent damage to those layers.\n\nHeat speeds the damage up. Charging to a hundred percent and draining to zero both put extra stress on the cell. Keeping it between twenty and eighty percent is gentler.\n\nYou cannot stop ageing, but you can slow it. *Treat your battery like a muscle, not a bucket.*",
            "data", 21, 520),
        new("arjun", "technology", "Vector Databases, Without the Hype",
            "What they actually store, why search by meaning works, and when you do not need one.",
            "A vector database stores lists of numbers that represent the meaning of text or images. Two items with similar meaning end up with similar numbers.\n\nThat is why you can search for a cozy winter drink and find hot chocolate, even though those words never match. The database finds the **closest** vectors, not the same words.\n\nBut if your data is small, a plain database with a text search is simpler and cheaper. Reach for vectors when meaning matters more than keywords.",
            "ai-ml,cloud,data", 19, 860),
        new("arjun", "science", "Inside a Black Hole, as Far as We Can Tell",
            "The honest answer is: we are not sure. Here is what the math does say.",
            "A black hole is a place where gravity is so strong that nothing, not even light, can escape once it crosses the edge called the event horizon.\n\nFrom outside, you would see an object slow down and fade as it approaches the edge. From the object's own point of view, it crosses without noticing anything special at first.\n\nWhat happens deeper is where our two best theories stop agreeing. *That disagreement is exactly why black holes are so exciting to physicists.*",
            "data", 14, 1105),
        new("arjun", "science", "A Beginner's Map of Machine Learning",
            "Supervised, unsupervised, reinforcement. Three ways a machine learns, in one page.",
            "Machine learning sounds like one thing but it is really three families.\n\n**Supervised learning** is learning with an answer key: here are photos, here are the labels, learn the pattern. **Unsupervised learning** has no key; the machine finds groups on its own. **Reinforcement learning** learns by trial, reward and penalty, like training a dog.\n\nMost real products mix them. Start with supervised learning, because it is the easiest to measure.",
            "ai-ml,career", 6, 640),

        // ---------- Rohan (5) ----------
        new("rohan", "technology", "ASP.NET Core Middleware Explained With a Coffee Shop",
            "Every web request walks through a line of small helpers. Here is the picture.",
            "Imagine ordering coffee. First someone checks your loyalty card, then someone takes your order, then the barista makes it, and on the way out a person hands you the receipt.\n\nASP.NET Core middleware works the same way. Each piece in the pipeline can look at the request, do something, then pass it on, and later look at the response on the way back.\n\nOrder matters. **Authentication must come before authorisation**, just as the card check must come before the discount.",
            "dotnet,webdev", 26, 930),
        new("rohan", "technology", "Entity Framework Core: Five Query Mistakes to Avoid",
            "Small habits that quietly turn a fast page into a slow one.",
            "EF Core hides the database so well that it is easy to forget it is there. These mistakes are the ones I see most.\n\nLoading whole tables then filtering in memory. Forgetting to use **AsNoTracking** for read-only pages. Calling the database inside a loop. Pulling every column when you need two. And skipping indexes on columns you search by.\n\nFix those five and most pages become noticeably faster without touching any hardware.",
            "dotnet,data", 20, 790),
        new("rohan", "technology", "Git Habits That Save Teams Hours",
            "Boring conventions that prevent most merge pain.",
            "Commit small and often. A commit should do one thing, and its message should say why, not just what.\n\nPull before you start work and rebase before you open a pull request. Keep branches short-lived: the longer a branch lives, the more painful its merge becomes.\n\n*Never commit secrets,* even by accident. If one slips in, rotate it immediately instead of hoping nobody noticed.",
            "open-source,career", 15, 480),
        new("rohan", "technology", "Why SQLite Is Good Enough for More Than You Think",
            "A single-file database that quietly runs a huge part of the world.",
            "SQLite lives in a single file and needs no server. That sounds like a toy, yet it ships inside every phone and most browsers.\n\nFor a small website, a student project or a prototype, it is perfect: no setup, easy backups, and fast reads. That is exactly why Aurora CMS uses it.\n\nIt struggles with heavy write traffic from many servers at once. *When you outgrow it, you will know,* and moving on is straightforward.",
            "dotnet,data,open-source", 11, 1010),
        new("rohan", "technology", "Accessible Web Forms in an Afternoon",
            "Labels, focus and error messages. Most of accessibility is just good manners.",
            "Every input needs a visible label, not just a placeholder that vanishes when you type. Screen readers and tired humans both depend on it.\n\nShow errors next to the field and say what to fix in plain words. Make sure the whole form works with only a keyboard.\n\nThese changes take an afternoon and help **everyone**, not only people using assistive tools.",
            "webdev,ux-design", 4, 215),

        // ---------- Sneha (3) ----------
        new("sneha", "design", "Typography Is the Cheapest Upgrade You Have",
            "Change one font and one line height. Watch the whole product grow up.",
            "Most interfaces are made of text, so typography is most of your design. Yet it is often left at the browser default.\n\nPick one friendly font for body text and one confident font for headings. Set line height around one and a half times the text size, and keep lines under seventy-five characters.\n\nThat is it. **Free, fast and almost always visible** in a first impression.",
            "ux-design,webdev", 17, 570),
        new("sneha", "design", "Color Systems That Survive a Redesign",
            "Name your colors by purpose, not by appearance, and they will outlive the brand.",
            "If your stylesheet has a color called blue-500, you are describing what it looks like. If it has one called accent, you are describing what it does.\n\nThe second approach survives a redesign. Change the one value and every button, link and highlight follows.\n\nStart with a handful of roles: background, surface, text, accent and danger. *Everything else is a variation.*",
            "ux-design,webdev", 10, 405),
        new("sneha", "design", "Microinteractions: The Details Users Feel But Never Notice",
            "A button that gently lifts. A heart that pops. Small moments make a product feel alive.",
            "A microinteraction is one small response to one small action: a toggle sliding, a card lifting on hover, a counter ticking up.\n\nThey tell the user that the system heard them. Done well, nobody notices them. Done badly, everybody does.\n\nKeep them short, under half a second, and respect people who prefer reduced motion. **Delight should never get in the way.**",
            "ux-design", 3, 190),

        // ---------- Neha (2) ----------
        new("neha", "lifestyle", "How I Study for Exams Without Burning Out",
            "Short sessions, real breaks and a plan I can actually keep.",
            "My old method was cramming until midnight and feeling terrible by the exam. The new one is calmer.\n\nI study in forty-minute blocks with a ten-minute break, put my phone in another room, and finish each session by writing three things I learned from memory. That last step is the **real** revision.\n\nSleep is not optional. A rested brain remembers more than a tired one that studied an hour longer.",
            "productivity,career", 12, 690),
        new("neha", "science", "The Evening Walk Habit",
            "Twenty minutes outside after dinner changed my sleep, my mood and my grades.",
            "I started walking after dinner just to get away from my desk. A month later my sleep had improved and my head felt clearer.\n\nThere is solid science behind it. Light movement helps digestion, evening light helps your body clock, and a screen-free stretch gives your mind room to wander.\n\nYou do not need a goal or a fitness tracker. *Just go out the door and come back.*",
            "productivity", 5, 355),

        // ---------- Vikram (2) ----------
        new("vikram", "business", "Understanding Unit Economics in Ten Minutes",
            "How much you earn from one customer, and how much it cost to get them.",
            "Unit economics asks a simple question: for every customer, do we make more than we spend?\n\nTwo numbers matter most. **Customer acquisition cost** is what you spend to win one customer. **Lifetime value** is what that customer pays you over time. If the first is bigger than the second, growth just makes the hole deeper.\n\nCalculate both before you spend a rupee on marketing.",
            "startups,data", 8, 430),
        new("vikram", "business", "What Student Founders Get Wrong About Customers",
            "You are not your customer, and your friends are definitely not.",
            "The most common mistake is asking friends if they like the idea. Friends are kind, and kindness is useless as data.\n\nTalk to strangers who have the problem. Ask how they solve it today, how much it costs them and what they have already tried. Do not pitch.\n\nIf nobody is currently trying to fix the problem, **it may not be a problem worth solving**.",
            "startups,career", 2, 260),

        // ---------- Priya (1) ----------
        new("priya", "lifestyle", "My Weekly Reset Checklist",
            "Thirty minutes every Sunday that make the rest of the week feel lighter.",
            "A weekly reset is not about being perfect. It is about starting Monday with a clear head. This is mine.\n\n[x] Clear the desk and the bag\n[x] Plan the three most important things this week\n[ ] Check upcoming deadlines\n[ ] Wash the clothes I need\n[ ] Message one friend I have not spoken to\n[ ] Lay out Monday's outfit\n\nIt takes half an hour and saves hours of low-level stress.",
            "productivity", 1, 150),
    };
}
