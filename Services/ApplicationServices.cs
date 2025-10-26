using Gamified_Educational_Database_Platform_.Data;
using Gamified_Educational_Database_Platform_.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Gamified_Educational_Database_Platform_.Services
{
    public class ApplicationServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _notificationHub;

        public ApplicationServices(ApplicationDbContext context, IHubContext<NotificationHub> notificationHub)
        {
            _context = context;
            _notificationHub = notificationHub;
        }

        public async Task SendNotificationAsync(string userId, string message, string urgencyLevel = "Normal")
        {
            var notification = new Models.Notification
            {
                UserId = userId,
                Message = message,
                UrgencyLevel = urgencyLevel,
                Timestamp = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            await _notificationHub.Clients.User(userId).SendAsync("ReceiveNotification", message);
        }

        public async Task MarkNotificationAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CheckPrerequisitesCompletedAsync(int courseId, string userId)
        {
            var course = await _context.Courses
                .Include(c => c.Prerequisites)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null || !course.Prerequisites.Any())
                return true;

            foreach (var prerequisite in course.Prerequisites)
            {
                var enrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.CourseId == prerequisite.RequiredCourseId && e.LearnerId == userId && e.CompletionStatus == "Completed");

                if (enrollment == null)
                    return false;
            }

            return true;
        }
    }
}
