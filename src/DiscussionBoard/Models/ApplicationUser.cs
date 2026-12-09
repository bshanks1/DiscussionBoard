using Microsoft.AspNetCore.Identity;

namespace DiscussionBoard.Models
{
    public class ApplicationUser : IdentityUser
    {
        public List<DiscussionThread> DiscussionThreads { get; set; } = new List<DiscussionThread>();
        public List<Post> Posts { get; set; } = new List<Post>();

        public string DisplayName { get; set; } = " ";
        public string AvatarId { get; set; } = "default";

        public List<int> likedThreads { get; set; } = new List<int>();
        public List<int> likedPosts { get; set; } = new List<int>();
        public List<int> dislikedThreads { get; set; } = new List<int>();
        public List<int> dislikedPosts { get; set; } = new List<int>();
    }
}
