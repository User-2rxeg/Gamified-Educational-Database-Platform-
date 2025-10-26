namespace Gamified_Educational_Database_Platform_.Models
{
    public class LeaderboardEntry
    {
        public int LeaderboardEntryId { get; set; }
        public int LeaderboardId { get; set; }
        public Leaderboard Leaderboard { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int Rank { get; set; }
        public int Score { get; set; }
    }
}
