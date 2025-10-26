namespace Gamified_Educational_Database_Platform_.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        public string UrgencyLevel { get; set; }
        public bool IsRead { get; set; }
    }
}
