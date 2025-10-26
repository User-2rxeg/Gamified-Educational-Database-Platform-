using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class LearnerSkill
    {
        public int Id { get; set; }
        
        [Required]
        public string LearnerId { get; set; } = string.Empty;
        public ApplicationUser Learner { get; set; } = null!;
        
        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;
        
        [Required]
        public string ProficiencyLevel { get; set; } = "Beginner";
        
        public string SkillName => Skill?.SkillName ?? string.Empty;
        
        public ICollection<SkillProgress> ProgressHistory { get; set; } = new List<SkillProgress>();
    }
}
