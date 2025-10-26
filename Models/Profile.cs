namespace Gamified_Educational_Database_Platform_.Models
{
    public class Profile
    {
        public int ProfileId { get; set; }
        public string LearnerId { get; set; } // FK to ApplicationUser
        public ApplicationUser Learner { get; set; }
        public string PreferredContentType { get; set; }
        public string EmotionalState { get; set; }
        public string PersonalityType { get; set; }
    }
}
