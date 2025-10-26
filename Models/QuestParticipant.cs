using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class QuestParticipant
    {
        [Key, Column(Order = 0)]
        public int QuestId { get; set; }

        [Key, Column(Order = 1)]
        public string LearnerId { get; set; } = string.Empty;

        public virtual Quest Quest { get; set; } = null!;
        public virtual ApplicationUser Learner { get; set; } = null!;

        [Required]
        public string CompletionStatus { get; set; } = "In Progress"; // In Progress, Completed, Abandoned

        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;

        public DateTime? CompletionDate { get; set; }

        public string? Notes { get; set; }

        public bool Completed { get; set; }

        public int? Progress { get; set; }
    }
}
