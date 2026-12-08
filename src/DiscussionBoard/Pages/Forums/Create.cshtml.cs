using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages.Forums
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class Create : PageModel
    {
        [BindProperty]
        public ForumInput Input { get; set; }
        public Forum forum { get; set; }
        private readonly ILogger _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IForumService forumService;

        public Create(UserManager<ApplicationUser> userManager, ILogger<Create> logger,  IForumService forumService)
        {
            _logger = logger;
            _userManager = userManager;
            this.forumService = forumService;
            Input = new ForumInput();
        }
        public async Task<IActionResult> OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (Input.Name.Length > 500 || Input.Description.Length > 500 || Input.Name.Length <= 0 ||
                Input.Description.Length <= 0)
            {
                _logger.LogError("Title and Content must be between 1 and 500 characters");
                return RedirectToPage("/Error");
            }

            else
            {
                forum = new Forum
                {
                    Name = Input.Name,
                    Description = Input.Description
                };

                forumService.AddAsync(forum);
                _logger.LogInformation("Forum {ForumId} created", forum.Id);
                return RedirectToPage("/Forums/Details", new { forumId = forum.Id });
            }
        }

        public class ForumInput
        {
            public string Name { get; set; }
            public string Description{ get; set; }
        }
    }
}
