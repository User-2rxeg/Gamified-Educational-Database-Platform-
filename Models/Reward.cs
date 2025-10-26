namespace Gamified_Educational_Database_Platform_.Models
{
    public class Reward
    {
        public int RewardId { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public string RewardType { get; set; }
        public int Points { get; set; }
        public DateTime EarnedDate { get; set; }
    }
}
