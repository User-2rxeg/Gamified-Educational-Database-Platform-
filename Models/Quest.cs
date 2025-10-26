using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Quest
    {
        [Key]
        public int QuestId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string DifficultyLevel { get; set; } = string.Empty;

        [Required]
        public string Criteria { get; set; } = string.Empty;

        public DateTime Deadline { get; set; }

        public int MaxNumParticipants { get; set; }

        [Required]
        public string InstructorId { get; set; } = string.Empty;

        public virtual ApplicationUser Instructor { get; set; } = null!;

        public virtual ICollection<QuestParticipant> Participants { get; set; } = new List<QuestParticipant>();

        public bool IsCollaborative { get; set; }

        public bool IsCompleted { get; set; }
    }
}
