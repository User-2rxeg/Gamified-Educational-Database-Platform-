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
    public class LeaderboardsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LeaderboardsController> _logger;

        public LeaderboardsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<LeaderboardsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var leaderboards = await _context.Leaderboards
                .Include(l => l.Entries)
                .ThenInclude(e => e.User)
                .ToListAsync();
            return View(leaderboards);
        }

        public async Task<IActionResult> MyRank(int leaderboardId)
        {
            var user = await _userManager.GetUserAsync(User);
            var entry = await _context.LeaderboardEntries
                .FirstOrDefaultAsync(e => e.LeaderboardId == leaderboardId && e.UserId == user.Id);
            return View(entry);
        }
    }
}
