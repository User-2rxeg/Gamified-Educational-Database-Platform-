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
    public class EmotionalFeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<EmotionalFeedbackController> _logger;

        public EmotionalFeedbackController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<EmotionalFeedbackController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Submit(int activityId, string emotionalState)
        {
            var user = await _userManager.GetUserAsync(User);
            var feedback = new EmotionalFeedback
            {
                ActivityId = activityId,
                LearnerId = user.Id,
                EmotionalState = emotionalState,
                Timestamp = DateTime.Now
            };
            _context.EmotionalFeedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Feedback submitted.";
            return RedirectToAction("Index", "Courses");
        }

        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Trends(int courseId)
        {
            var feedbacks = await _context.EmotionalFeedbacks
                .Where(f => f.Activity.Module.CourseId == courseId)
                .GroupBy(f => f.EmotionalState)
                .Select(g => new { State = g.Key, Count = g.Count() })
                .ToListAsync();
            return View(feedbacks);
        }
    }
}
