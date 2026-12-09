using System.Security.Claims;
using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using DiscussionBoard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Pages.Discussions
{
    [Authorize]
    public class Edit : PageModel
    {
        [BindProperty]
        public DiscussionEditViewModel Input { get; set; }
        [BindProperty(SupportsGet = true)]
        public int threadid { get; set; }
        public DiscussionThread Thread { get; set; }
        private readonly IDiscussionThreadService ThreadService;
        private readonly IApplicationAuthorizationService ApplicationAuthorizationService;
        private readonly ILogger<Edit> _logger;
        public string SuccessMessage { get; set; } = " ";

        public Edit(IDiscussionThreadService _threadService, IApplicationAuthorizationService applicationAuthorizationService,  ILogger<Edit> logger)
        {
            ThreadService = _threadService;
            Input = new  DiscussionEditViewModel();
            ApplicationAuthorizationService = applicationAuthorizationService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            if (ThreadService.GetAsync(threadid).Result == null)
            {
                return NotFound();
            }

            Thread = ThreadService.GetAsync(threadid).Result;

            if (ApplicationAuthorizationService.CanEditAsync(User, Thread).Result)
            {
                return Page();
            }

            _logger.LogWarning("Attempt to edit thread {ThreadId} failed, User not authorized", threadid);
            return Forbid();
        }

        public async Task<IActionResult> OnPost()
        {
            Thread = ThreadService.GetAsync(threadid).Result;

            if (ApplicationAuthorizationService.CanEditAsync(User, Thread).Result)
            {

                if (Input.Title.Length > 160 || Input.Content.Length > 1000 || Input.Title.Length < 3 ||
                    Input.Content.Length < 1)
                {
                    RedirectToPage("/Error");
                }

                else
                {
                    Thread.Title = Input.Title;
                    Thread.Content = Input.Content;

                    ThreadService.UpdateAsync(Thread);
                    SuccessMessage = $"Thread has been updated!";
                    _logger.LogInformation("Thread {threadId} has been updated!", Thread.Id);
                    return Page();
                }
            }

            _logger.LogWarning("Attempt to edit thread {ThreadId} failed, User not authorized", threadid);
            return Forbid();
        }
    }
}
