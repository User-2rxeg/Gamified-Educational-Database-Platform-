namespace Gamified_Educational_Database_Platform_.Models
{
    public class SkillProgress
    {
        public int SkillProgressId { get; set; }
        public int LearnerSkillId { get; set; }
        public LearnerSkill LearnerSkill { get; set; }
        public DateTime Date { get; set; }
        public string Progress { get; set; } // or chart data
    }
}
