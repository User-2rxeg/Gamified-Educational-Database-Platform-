using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Assessment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ModuleId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public int MaxPoints { get; set; }

        public Module Module { get; set; }
        public ICollection<AssessmentScore> Scores { get; set; }
    }
}
