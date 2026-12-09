using DiscussionBoard.Data;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages;

public class IndexModel : PageModel
{
    public IServiceProvider ServiceProvider { get; set; }
    public ApplicationDbContext DbContext { get; set; }
    public int UserCount { get; set; } = 0;
    public int ForumCount { get; set; } = 0;
    public int ThreadCount { get; set; } = 0;
    public int PostCount { get; set; } = 0;

    public IndexModel(IServiceProvider serviceProvider, ApplicationDbContext db)
    {
        ServiceProvider = serviceProvider;
        DbContext = db;
    }
    public void OnGet()
    {
        //DevelopmentSeedService.SeedAsync(ServiceProvider).Wait();
        UserCount = DbContext.Users.Count();
        ForumCount = DbContext.Forums.Count();
        ThreadCount = DbContext.DiscussionThreads.Count();
        PostCount = DbContext.Posts.Count();
    }
}
