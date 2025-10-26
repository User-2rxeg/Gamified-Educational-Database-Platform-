namespace Gamified_Educational_Database_Platform_.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public int ForumId { get; set; }
        public DiscussionForum Forum { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
