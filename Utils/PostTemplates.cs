namespace AuroraCms.Utils;

// A starter template shown on the "Choose a template" page before writing a post.
public class PostTemplate
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-file-text";
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public static class PostTemplates
{
    public static readonly List<PostTemplate> All = new()
    {
        new PostTemplate
        {
            Key = "example",
            Name = "Example Post",
            Icon = "bi-stars",
            Description = "A fully written sample article. Edit it, repurpose it, or publish it as-is to see how a real post looks.",
            Title = "Why Writing in Public Makes You a Better Developer",
            Excerpt = "Publishing your thinking, not just your code, changes how you learn and how fast you improve.",
            Content = "Most developers write constantly — commit messages, pull request descriptions, Slack explanations — but rarely in a place anyone else will read later. That's a missed opportunity.\n\nWriting a post forces a different kind of thinking than writing code. Code only has to work. A post has to be understood by someone who wasn't in your head while you were solving the problem. That gap is where the real learning happens — you find the parts you only sort of understood once you try to explain them clearly.\n\n**It doesn't have to be polished.** A short post about a bug you fixed, a pattern you finally understood, or a tool you tried is enough. Nobody is grading it. The goal is the habit, not the audience.\n\nStart with whatever you solved this week. Explain it like you're writing it for yourself six months from now, confused and in a hurry. That's usually the most useful post you can write."
        },
        new PostTemplate
        {
            Key = "blank",
            Name = "Blank Canvas",
            Icon = "bi-file-earmark",
            Description = "Start from nothing. A clean, empty post for when you already know exactly what you want to say.",
            Title = "",
            Excerpt = "",
            Content = ""
        },
        new PostTemplate
        {
            Key = "howto",
            Name = "How-To Guide",
            Icon = "bi-list-check",
            Description = "A structured walkthrough: intro, requirements, numbered steps, wrap-up. Good for tutorials.",
            Title = "How to [Do The Thing]",
            Excerpt = "A step-by-step guide to [the result readers will get].",
            Content = "**Introduction**\n\nBriefly explain what readers will learn here and why it's worth their time.\n\n**What You'll Need**\n\nList any tools, accounts, or background knowledge required before starting.\n\n**Step 1: [First step]**\n\nExplain the first step in enough detail that someone can actually follow it.\n\n**Step 2: [Second step]**\n\nExplain the second step.\n\n**Step 3: [Third step]**\n\nExplain the third step.\n\n**Wrapping Up**\n\nSummarize what was accomplished and suggest a logical next step."
        },
        new PostTemplate
        {
            Key = "checklist",
            Name = "Checklist / To-Do",
            Icon = "bi-check2-square",
            Description = "A clean to-do style list — great for roadmaps, release checklists, or 'things to do before X'.",
            Title = "[Checklist Title] — Everything You Need Before [Goal]",
            Excerpt = "A simple checklist covering everything you need to get [goal] done.",
            Content = "A short line explaining what this checklist is for and who it's for.\n\n[ ] First thing to do\n[ ] Second thing to do\n[x] Something already done (shows checked)\n[ ] Fourth thing to do\n[ ] Fifth thing to do\n\nAny notes after the list go in a normal paragraph like this one, separated by a blank line."
        },
        new PostTemplate
        {
            Key = "listicle",
            Name = "Listicle",
            Icon = "bi-card-list",
            Description = "A numbered rundown of points, tips, or recommendations. Quick to write, quick to read.",
            Title = "5 [Things] Every [Audience] Should Know",
            Excerpt = "A quick rundown of [the list topic] worth knowing about.",
            Content = "**Introduction**\n\nSet up why this list matters and who it's for.\n\n**1. [First point]**\n\nExplain it in a few sentences.\n\n**2. [Second point]**\n\nExplain it.\n\n**3. [Third point]**\n\nExplain it.\n\n**4. [Fourth point]**\n\nExplain it.\n\n**5. [Fifth point]**\n\nExplain it.\n\n**Final Thoughts**\n\nWrap up with the one takeaway you want readers to remember."
        },
    };

    public static PostTemplate? Find(string? key) => All.FirstOrDefault(t => t.Key == key);
}
