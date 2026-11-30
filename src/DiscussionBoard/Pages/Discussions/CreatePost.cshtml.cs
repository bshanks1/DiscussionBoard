using System.Security.Claims;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages.Discussions
{
    public class CreatePost : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; }
        [BindProperty (SupportsGet = true)]
        public int threadId { get; set; }
        public Post post { get; set; }
        private readonly ILogger _logger;
        private readonly IPostService postService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreatePost(IPostService _postService, UserManager<ApplicationUser> userManager, ILogger<Create> logger)
        {
            _logger = logger;
            postService = _postService;
            _userManager = userManager;
            Input = new InputModel();
        }

        public async Task<IActionResult> OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            return Page();
        }

        public void OnPost()
        {
            if (Input.Title.Length > 500 || Input.Content.Length > 500 || Input.Title.Length <= 0 ||
                Input.Content.Length <= 0)
            {
                _logger.LogError("Title and Content must be between 1 and 500 characters");
                RedirectToPage("/Error");
            }

            else
            {
                post = new Post()
                {
                    Title = Input.Title,
                    Content = Input.Content,
                    ApplicationUserId = _userManager.GetUserId(User),
                    ApplicationUser = _userManager.GetUserAsync(User).GetAwaiter().GetResult(),
                    CreatedAt = DateTimeOffset.UtcNow,
                    DiscussionThreadId = threadId
                };

                postService.AddAsync(post);
                _logger.LogInformation("Post {PostId} created in Thread {ThreadId}", post.Id, threadId);
            }
        }

        public class InputModel
        {
            public string Title { get; set; }
            public string Content { get; set; }
        }

    }
}
