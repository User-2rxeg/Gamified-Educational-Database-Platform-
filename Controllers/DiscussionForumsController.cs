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
    public class DiscussionForumsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DiscussionForumsController> _logger;

        public DiscussionForumsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DiscussionForumsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int moduleId)
        {
            var forums = await _context.DiscussionForums
                .Where(f => f.ModuleId == moduleId)
                .Include(f => f.Posts)
                .ThenInclude(p => p.User)
                .ToListAsync();
            return View(forums);
        }

        [HttpPost]
        public async Task<IActionResult> AddPost(int forumId, string content)
        {
            var user = await _userManager.GetUserAsync(User);
            var post = new Post
            {
                ForumId = forumId,
                UserId = user.Id,
                Content = content,
                Timestamp = DateTime.Now
            };
            _context.Posts.Add(post);
            var forum = await _context.DiscussionForums.FindAsync(forumId);
            forum.LastActive = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Post added.";
            return RedirectToAction("Index", new { moduleId = forum.ModuleId });
        }

        [Authorize(Roles = "Instructor,Admin")]
        public IActionResult Create(int moduleId)
        {
            ViewBag.ModuleId = moduleId;
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Create(DiscussionForum forum, int moduleId)
        {
            forum.ModuleId = moduleId;
            var module = await _context.Modules.FindAsync(moduleId);
            forum.CourseId = module.CourseId;
            _context.DiscussionForums.Add(forum);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Forum created.";
            return RedirectToAction("Index", new { moduleId });
        }
    }
}
