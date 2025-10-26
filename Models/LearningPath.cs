namespace Gamified_Educational_Database_Platform_.Models
{
    public class LearningPath
    {
        public int LearningPathId { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public int ProfileId { get; set; }
        public Profile Profile { get; set; }
        public string CompletionStatus { get; set; }
        public string CustomContent { get; set; }
        public string AdaptiveRules { get; set; }
    }
}
