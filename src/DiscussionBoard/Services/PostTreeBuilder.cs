using DiscussionBoard.Authorization;
using DiscussionBoard.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DiscussionBoard.Services
{
    /// <summary>Instructor-supplied in-memory tree assembly; students write the EF query, not this algorithm.</summary>
    public static class PostTreeBuilder
    {
        public sealed class Node(Post post, UserManager<ApplicationUser> userManager, IApplicationAuthorizationService authorizationService) : PageModel
        {
            public Post Post { get; } = post;
            public List<Node> Replies { get; } = new();
            public UserManager<ApplicationUser> UserManager { get; } = userManager;
            public IApplicationAuthorizationService AuthorizationService { get; } = authorizationService;
            [BindProperty]
            public ReplyInput Input { get; } = new();

            public Post newReply = new();

            public IActionResult OnPost()
            {
                newReply = new Post()
                {
                    Title = Input.Title,
                    Content = Input.Content,
                    ApplicationUserId = UserManager.GetUserId(User),
                    ApplicationUser = UserManager.GetUserAsync(User).GetAwaiter().GetResult(),
                    CreatedAt = DateTimeOffset.UtcNow,
                };

                return RedirectToPage("/Forums/Index");
            }

            public class ReplyInput
            {
                public string Title = "title";
                public string Content { get; set; }
            }
        }
        public static List<Node> Build(IEnumerable<Post> posts,  UserManager<ApplicationUser> userManager, IApplicationAuthorizationService authorizationService)
        {
            var roots = new List<Node>();
            var nodes = new Dictionary<int, Node>();

            foreach (Post post in posts)
            {
                nodes[post.Id] = new Node(post, userManager, authorizationService);
            }

            foreach (Node node in nodes.Values)
            {
                int? parentId = node.Post.ParentPostId;

                if (parentId.HasValue && // Build the post replies to other posts hierarchy
                    parentId.Value != node.Post.Id &&
                    nodes.TryGetValue(parentId.Value, out Node? parent))
                {
                    parent.Replies.Add(node);
                }
                else // Without a parent post, this is a reply directly to the discussion itself
                {
                    roots.Add(node);
                }
            }

            return roots.OrderBy(n => n.Post.CreatedAt).ThenBy(n => n.Post.Id).ToList();
        }
    }
}
