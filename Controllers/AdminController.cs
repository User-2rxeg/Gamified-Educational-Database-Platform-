using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Data;
using Gamified_Educational_Database_Platform_.Models;
using System.Threading.Tasks;

namespace Gamified_Educational_Database_Platform_.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        // View learner's profile information
        public async Task<IActionResult> ViewLearnerInfo(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var profile = await _context.Profiles
                .Include(p => p.Learner)
                .FirstOrDefaultAsync(p => p.LearnerId == id);

            return View(profile);
        }

        // Remove learner's personalization profile
        [HttpPost]
        public async Task<IActionResult> RemoveLearnerProfile(string id)
        {
            var profile = await _context.Profiles.FindAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            _context.Profiles.Remove(profile);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Admin removed profile for learner {id}");
            return RedirectToAction(nameof(Index));
        }

        // Remove instructor account
        [HttpPost]
        public async Task<IActionResult> RemoveInstructor(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, "Instructor"))
            {
                return BadRequest("User is not an instructor");
            }

            // Check if instructor has any active courses
            var hasActiveCourses = await _context.Courses
                .AnyAsync(c => c.InstructorId == id);

            if (hasActiveCourses)
            {
                TempData["Error"] = "Cannot remove instructor with active courses";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                _logger.LogInformation($"Admin removed instructor account {id}");
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return RedirectToAction(nameof(Index));
        }

        // Delete learner account
        [HttpPost]
        public async Task<IActionResult> DeleteLearner(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, "Learner"))
            {
                return BadRequest("User is not a learner");
            }

            // Remove associated data
            var profile = await _context.Profiles.FindAsync(id);
            if (profile != null)
            {
                _context.Profiles.Remove(profile);
            }

            var enrollments = await _context.Enrollments
                .Where(e => e.LearnerId == id)
                .ToListAsync();
            _context.Enrollments.RemoveRange(enrollments);

            var questParticipations = await _context.QuestParticipants
                .Where(qp => qp.LearnerId == id)
                .ToListAsync();
            _context.QuestParticipants.RemoveRange(questParticipations);

            await _context.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                _logger.LogInformation($"Admin deleted learner account {id}");
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return RedirectToAction(nameof(Index));
        }

        // View interaction logs
        public async Task<IActionResult> ViewLogs(string id)
        {
            var logs = await _context.InteractionLogs
                .Include(l => l.Learner)
                .Where(l => l.LearnerId == id)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();

            return View(logs);
        }

        // View emotional feedback trends
        public async Task<IActionResult> ViewEmotionalTrends(int courseId)
        {
            var trends = await _context.EmotionalFeedbacks
                .Include(ef => ef.Learner)
                .Include(ef => ef.Activity)
                .Where(ef => ef.Activity.Module.CourseId == courseId)
                .OrderByDescending(ef => ef.Timestamp)
                .ToListAsync();

            return View(trends);
        }

        // Course management
        public async Task<IActionResult> RemoveCourse(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            if (course.Enrollments.Any())
            {
                TempData["Error"] = "Cannot remove course with enrolled students";
                return RedirectToAction(nameof(Index));
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Admin removed course {id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
