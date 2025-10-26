using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Models;
using Gamified_Educational_Database_Platform_.Data;
using Gamified_Educational_Database_Platform_.Models.ViewModels;

namespace Gamified_Educational_Database_Platform_.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DashboardController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new DashboardViewModel
            {
                User = user,
                EnrolledCourses = await _context.Enrollments
                    .Where(e => e.LearnerId == user.Id)
                    .Select(e => e.Course)
                    .ToListAsync(),
                    
                TeachingCourses = user.Role == "Instructor" 
                    ? await _context.Courses
                        .Where(c => c.InstructorId == user.Id)
                        .ToListAsync()
                    : new List<Course>(),

                UpcomingAssessments = await _context.Assessments
                    .Where(a => a.Deadline > DateTime.Now)
                    .Include(a => a.Module)
                    .ThenInclude(m => m.Course)
                    .Where(a => a.Module.Course.InstructorId == user.Id || 
                               _context.Enrollments.Any(e => 
                                   e.LearnerId == user.Id && 
                                   e.CourseId == a.Module.CourseId))
                    .OrderBy(a => a.Deadline)
                    .Take(5)
                    .ToListAsync(),

                PendingAssessments = user.Role == "Learner"
                    ? await _context.AssessmentScores
                        .Where(s => s.LearnerId == user.Id && !s.IsGraded)
                        .Select(s => s.Assessment)
                        .ToListAsync()
                    : new List<Assessment>(),

                ActiveQuests = await _context.QuestParticipants
                    .Where(qp => qp.LearnerId == user.Id)
                    .Select(qp => qp.Quest)
                    .Where(q => !q.IsCompleted && q.Deadline > DateTime.Now)
                    .ToListAsync(),

                UnreadNotifications = await _context.Notifications
                    .Where(n => n.UserId == user.Id && !n.IsRead)
                    .ToListAsync(),

                Statistics = new Dictionary<string, int>
                {
                    { "Total Points", await _context.Rewards
                        .Where(r => r.LearnerId == user.Id)
                        .SumAsync(r => r.Points) },
                        
                    { "Completed Courses", await _context.Enrollments
                        .Where(e => e.LearnerId == user.Id && e.CompletedDate != null)
                        .CountAsync() },
                        
                    { "Active Quests", await _context.QuestParticipants
                        .Where(qp => qp.LearnerId == user.Id && !qp.Quest.IsCompleted)
                        .CountAsync() }
                }
            };

            return View(viewModel);
        }
    }
}
