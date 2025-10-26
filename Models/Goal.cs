namespace Gamified_Educational_Database_Platform_.Models
{
    public class Goal
    {
        public int GoalId { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public string Status { get; set; }
        public DateTime Deadline { get; set; }
        public string Description { get; set; }
    }
}
