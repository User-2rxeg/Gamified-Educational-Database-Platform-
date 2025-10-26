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
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<ProfileController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.LearnerId == user.Id);
            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.LearnerId == user.Id);
            return View(profile);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Profile profile)
        {
            var user = await _userManager.GetUserAsync(User);
            profile.LearnerId = user.Id;
            _context.Profiles.Update(profile);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UploadPicture(IFormFile profilePicture)
        {
            var user = await _userManager.GetUserAsync(User);
            if (profilePicture != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePicture.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }
                user.ProfilePicturePath = "/images/" + fileName;
                await _userManager.UpdateAsync(user);
                TempData["Success"] = "Profile picture uploaded successfully.";
            }
            return RedirectToAction("Index");
        }

        // Goals
        public async Task<IActionResult> Goals()
        {
            var user = await _userManager.GetUserAsync(User);
            var goals = await _context.Goals.Where(g => g.LearnerId == user.Id).ToListAsync();
            return View(goals);
        }

        [HttpPost]
        public async Task<IActionResult> AddGoal(string description, DateTime deadline)
        {
            var user = await _userManager.GetUserAsync(User);
            var goal = new Goal { LearnerId = user.Id, Description = description, Deadline = deadline, Status = "Active" };
            _context.Goals.Add(goal);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Goal added.";
            return RedirectToAction("Goals");
        }

        // Learning Paths
        public async Task<IActionResult> LearningPaths()
        {
            var user = await _userManager.GetUserAsync(User);
            var paths = await _context.LearningPaths.Where(lp => lp.LearnerId == user.Id).ToListAsync();
            return View(paths);
        }
    }
}
