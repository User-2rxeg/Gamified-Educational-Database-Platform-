using System.Collections.Generic;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Achievement
    {
        public int AchievementId { get; set; }
        public string Description { get; set; }
        public DateTime DateEarned { get; set; }
        public string Type { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public string InstructorId { get; set; }
        public ApplicationUser Instructor { get; set; }
    }
}
