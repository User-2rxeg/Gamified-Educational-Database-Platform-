using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class AssessmentScore
    {
        public int Id { get; set; }
        
        public int AssessmentId { get; set; }
        public Assessment Assessment { get; set; } = null!;
        
        [Required]
        public string LearnerId { get; set; } = string.Empty;
        public ApplicationUser Learner { get; set; } = null!;
        
        public int Points { get; set; }
        
        public bool IsGraded { get; set; }
        
        public DateTime? GradedAt { get; set; }
    }
}
