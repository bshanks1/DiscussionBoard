using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages.Forums
{
    public class Details : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int forumid { get; set; }

        public Forum forum { get; set; }

        private readonly IForumService _forums;
        private readonly IDiscussionThreadService _threads;
        private readonly ILogger<Details> _logger;
        public UserManager<ApplicationUser> userManager;
        public IApplicationAuthorizationService ApplicationAuthorizationService { get; }
        [BindProperty]
        public int threadToVoteId { get; set; }
        public DiscussionThread threadToVote { get; set; }

        public Details(IForumService forums, IDiscussionThreadService threads, ILogger<Details> logger, UserManager<ApplicationUser> userManager,  IApplicationAuthorizationService applicationAuthorizationService)
        {
            _forums = forums;
            _threads = threads;
            _logger = logger;
            this.userManager = userManager;
            ApplicationAuthorizationService = applicationAuthorizationService;
        }

        public async Task<IActionResult> OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }
            else
            {
                forum = _forums.GetAsync(forumid).GetAwaiter().GetResult();

                foreach (DiscussionThread thread in _threads.GetForForumAsync(forumid).GetAwaiter().GetResult())
                {
                    forum.DiscussionThreads.Add(thread);
                }

                _logger.LogInformation("Forum page loaded successfully.");
            }

            return Page();
        }

        public IActionResult OnPostVote()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            if (userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Contains(threadToVoteId))
            {
                _logger.LogInformation("Duplicate vote for thread attempted");
                return RedirectToPage("/Forums/Index");
            }

            if(userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Contains(threadToVoteId))
            {
                userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Add(threadToVoteId);
                userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Remove(threadToVoteId);
            }
            else
            {
                userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Add(threadToVoteId);
            }

            threadToVote = _threads.GetAsync(threadToVoteId).GetAwaiter().GetResult();
            threadToVote.voteCount++;
            _threads.UpdateAsync(threadToVote);
            userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Add(threadToVoteId);
            userManager.UpdateAsync(userManager.GetUserAsync(User).GetAwaiter().GetResult());
            return RedirectToPage("/Forums/Index");
        }

        public IActionResult OnPostDownVote()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            if (userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Contains(threadToVoteId))
            {
                _logger.LogInformation("Duplicate vote for thread attempted");
                return RedirectToPage("/Forums/Index");
            }

            if(userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Contains(threadToVoteId))
            {
                userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Add(threadToVoteId);
                userManager.GetUserAsync(User).GetAwaiter().GetResult().likedThreads.Remove(threadToVoteId);
            }
            else
            {
                userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Add(threadToVoteId);
            }
            threadToVote = _threads.GetAsync(threadToVoteId).GetAwaiter().GetResult();
            threadToVote.voteCount--;
            _threads.UpdateAsync(threadToVote);
            userManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedThreads.Add(threadToVoteId);
            userManager.UpdateAsync(userManager.GetUserAsync(User).GetAwaiter().GetResult());
            return RedirectToPage("/Forums/Index");
        }
    }
}
