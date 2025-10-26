namespace Gamified_Educational_Database_Platform_.Models
{
    public class InteractionLog
    {
        public int InteractionLogId { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
        public string Details { get; set; }
    }
}
