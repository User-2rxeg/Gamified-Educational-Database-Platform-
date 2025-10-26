using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Models;
using Gamified_Educational_Database_Platform_.Data;

namespace Gamified_Educational_Database_Platform_.Controllers
{
    [Authorize]
    public class AssessmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssessmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var assessments = await _context.AssessmentScores
                .Where(s => s.LearnerId == user.Id)
                .Include(s => s.Assessment)
                .Select(s => s.Assessment)
                .ToListAsync();
            return View(assessments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var score = await _context.AssessmentScores
                .FirstOrDefaultAsync(s => s.AssessmentId == id && s.LearnerId == user.Id);
            if (score == null) return NotFound();
            return View(score);
        }

        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Analytics(int id)
        {
            var scores = await _context.AssessmentScores
                .Where(s => s.AssessmentId == id)
                .Include(s => s.Learner)
                .ToListAsync();
            var average = scores.Average(s => s.Points);
            ViewBag.Average = average;
            return View(scores);
        }

        [Authorize(Roles = "Instructor")]
        public IActionResult Create(int moduleId)
        {
            ViewBag.ModuleId = moduleId;
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(Assessment assessment, int moduleId)
        {
            assessment.ModuleId = moduleId;
            _context.Assessments.Add(assessment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Assessment created.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> UpdateScore(int assessmentId, string learnerId, int points)
        {
            var score = await _context.AssessmentScores
                .FirstOrDefaultAsync(s => s.AssessmentId == assessmentId && s.LearnerId == learnerId);
            if (score == null)
            {
                score = new AssessmentScore { AssessmentId = assessmentId, LearnerId = learnerId, Points = points };
                _context.AssessmentScores.Add(score);
            }
            else
            {
                score.Points = points;
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Score updated.";
            return RedirectToAction("Analytics", new { id = assessmentId });
        }

        // Notification for upcoming assessment
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> SendNotification(int assessmentId)
        {
            var assessment = await _context.Assessments.FindAsync(assessmentId);
            var learners = await _context.Enrollments
                .Where(e => e.CourseId == assessment.Module.CourseId)
                .Select(e => e.LearnerId)
                .ToListAsync();
            foreach (var learnerId in learners)
            {
                var notification = new Notification
                {
                    UserId = learnerId,
                    Message = $"Upcoming assessment: {assessment.Title} on {assessment.Deadline}",
                    Timestamp = DateTime.Now,
                    UrgencyLevel = "High"
                };
                _context.Notifications.Add(notification);
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Notifications sent.";
            return RedirectToAction("Index");
        }
    }
}
