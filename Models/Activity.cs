using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Activity
    {
        public int Id { get; set; }
        
        [Required]
        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
        
        [Required]
        public string ActivityType { get; set; } = string.Empty;
        
        [Required]
        public string InstructionDetails { get; set; } = string.Empty;
        
        public int MaxPoints { get; set; }
        
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
        
        public ICollection<EmotionalFeedback> EmotionalFeedbacks { get; set; } = new List<EmotionalFeedback>();
    }
}
