using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Module
    {
        public int ModuleId { get; set; }
        
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public string Difficulty { get; set; } = string.Empty;
        
        public string CompletionStatus { get; set; } = "Not Started";
        
        public ICollection<Activity> Activities { get; set; } = new List<Activity>();
        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        public ICollection<DiscussionForum> DiscussionForums { get; set; } = new List<DiscussionForum>();
    }
}
