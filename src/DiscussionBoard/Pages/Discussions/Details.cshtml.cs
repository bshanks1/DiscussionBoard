using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages.Discussions
{
    public class Details : PageModel
    {
        private readonly ILogger<Details> _logger;
        private readonly IDiscussionThreadService _threadService;
        private readonly IPostService _postService;
        [BindProperty (SupportsGet = true)]
        public int threadId { get; set; }
        public DiscussionThread Thread { get; set; }
        public UserManager<ApplicationUser> UserManager { get; }

        public List<PostTreeBuilder.Node> nodes;
        public IApplicationAuthorizationService AuthorizationService;
        [BindProperty]
        public int postToVoteId { get; set; }
        public Post postToVote { get; set; }

        public Details(ILogger<Details> logger, IDiscussionThreadService threadService, IPostService postService,  UserManager<ApplicationUser> userManager,  IApplicationAuthorizationService authorizationService)
        {
            _logger = logger;
            _threadService = threadService;
            _postService = postService;
            UserManager = userManager;
            AuthorizationService  = authorizationService;
        }

        public async Task<IActionResult> OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {
                //return Challenge();
            }

            Thread = _threadService.GetAsync(threadId).Result;
            nodes = PostTreeBuilder.Build(_postService.GetForThreadAsync(threadId).Result, UserManager, AuthorizationService);
            return Page();
        }

        public IActionResult OnPostVote()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            if (UserManager.GetUserAsync(User).GetAwaiter().GetResult().likedPosts.Contains(postToVoteId))
            {
                _logger.LogInformation("Duplicate vote for post attempted");
                return RedirectToPage("/Forums/Index");
            }
            if(UserManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedPosts.Contains(postToVoteId))
            {
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().likedPosts.Add(postToVoteId);
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedPosts.Remove(postToVoteId);
            }
            else
            {
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().likedPosts.Add(postToVoteId);
            }
            postToVote = _postService.GetAsync(postToVoteId).GetAwaiter().GetResult();
            postToVote.voteCount++;
            _postService.UpdateAsync(postToVote);
            UserManager.UpdateAsync(UserManager.GetUserAsync(User).GetAwaiter().GetResult());
            return RedirectToPage("/Forums/Index");
        }

        public IActionResult OnPostDownVote()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }
            if (UserManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedPosts.Contains(postToVoteId))
            {
                _logger.LogInformation("Duplicate vote for thread attempted");
                return RedirectToPage("/Forums/Index");
            }
            if(UserManager.GetUserAsync(User).GetAwaiter().GetResult().likedPosts.Contains(postToVoteId))
            {
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedPosts.Add(postToVoteId);
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().likedPosts.Remove(postToVoteId);
            }
            else
            {
                UserManager.GetUserAsync(User).GetAwaiter().GetResult().dislikedPosts.Add(postToVoteId);
            }
            postToVote = _postService.GetAsync(postToVoteId).GetAwaiter().GetResult();
            postToVote.voteCount--;
            _postService.UpdateAsync(postToVote);
            UserManager.UpdateAsync(UserManager.GetUserAsync(User).GetAwaiter().GetResult());
            return RedirectToPage("/Forums/Index");
        }
    }
}

