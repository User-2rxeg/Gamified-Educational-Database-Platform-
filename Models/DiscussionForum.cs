using System.Collections.Generic;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class DiscussionForum
    {
        public int ForumId { get; set; }
        public int ModuleId { get; set; }
        public Module Module { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime LastActive { get; set; }
        public ICollection<Post> Posts { get; set; }
    }
}
