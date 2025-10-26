using System.Collections.Generic;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Leaderboard
    {
        public int LeaderboardId { get; set; }
        public string Title { get; set; }
        public ICollection<LeaderboardEntry> Entries { get; set; }
    }
}
