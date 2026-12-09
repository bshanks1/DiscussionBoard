using DiscussionBoard.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Models
{
    public class DiscussionThreadUserManager
    {
        public DiscussionThread thread;
        public UserManager<ApplicationUser> userManager;
        public IApplicationAuthorizationService ApplicationAuthorizationService {get; set;}
        [BindProperty]
        public string stringVoteNumber {get; set;}
        public int voteNumber {get; set;}

        public DiscussionThreadUserManager(DiscussionThread thread, UserManager<ApplicationUser> userManager, IApplicationAuthorizationService applicationAuthorizationService)
        {
            this.thread = thread;
            this.userManager = userManager;
            ApplicationAuthorizationService = applicationAuthorizationService;
        }

        public void OnPost()
        {

        }
    }
}
