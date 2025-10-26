using System.ComponentModel.DataAnnotations;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Skill
    {
        public int SkillId { get; set; }
        
        [Required]
        public string SkillName { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public ICollection<LearnerSkill> LearnerSkills { get; set; } = new List<LearnerSkill>();
    }
}
