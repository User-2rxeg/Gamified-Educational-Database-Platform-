using Gamified_Educational_Database_Platform_.Models;

namespace Gamified_Educational_Database_Platform_.Models.ViewModels
{
    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; }
        public IEnumerable<Course> EnrolledCourses { get; set; }
        public IEnumerable<Course> TeachingCourses { get; set; }
        public IEnumerable<Activity> RecentActivities { get; set; }
        public IEnumerable<Assessment> UpcomingAssessments { get; set; }
        public IEnumerable<Notification> UnreadNotifications { get; set; }
        public IEnumerable<Quest> ActiveQuests { get; set; }
        public IEnumerable<Achievement> RecentAchievements { get; set; }

        public class Statistics
        {
            public int CompletedCourses { get; set; }
            public int AverageScore { get; set; }
            public int TotalPoints { get; set; }
            public int QuestsCompleted { get; set; }
            public int BadgesEarned { get; set; }
        }

        public Statistics Progress { get; set; }
    }
}
