namespace Gamified_Educational_Database_Platform_.Models
{
    public class EmotionalFeedback
    {
        public int EmotionalFeedbackId { get; set; }
        public int ActivityId { get; set; }
        public Activity Activity { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public DateTime Timestamp { get; set; }
        public string EmotionalState { get; set; }
    }
}
