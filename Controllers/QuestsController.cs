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
    public class QuestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public QuestsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var quests = await _context.QuestParticipants
                .Where(qp => qp.LearnerId == user.Id && qp.Quest.Deadline > DateTime.Now)
                .Include(qp => qp.Quest)
                .Select(qp => qp.Quest)
                .ToListAsync();
            return View(quests);
        }

        public async Task<IActionResult> Participants(int id)
        {
            var participants = await _context.QuestParticipants
                .Where(qp => qp.QuestId == id)
                .Include(qp => qp.Learner)
                .ToListAsync();
            return View(participants);
        }

        [HttpPost]
        public async Task<IActionResult> Join(int questId)
        {
            var user = await _userManager.GetUserAsync(User);
            var quest = await _context.Quests.FindAsync(questId);
            var currentParticipants = await _context.QuestParticipants.CountAsync(qp => qp.QuestId == questId);
            if (currentParticipants >= quest.MaxNumParticipants)
            {
                TempData["Error"] = "Quest is full.";
                return RedirectToAction("Index");
            }
            var participant = new QuestParticipant { QuestId = questId, LearnerId = user.Id };
            _context.QuestParticipants.Add(participant);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Joined quest.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Instructor")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(Quest quest)
        {
            var user = await _userManager.GetUserAsync(User);
            quest.InstructorId = user.Id;
            _context.Quests.Add(quest);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Quest created.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var quest = await _context.Quests.FindAsync(id);
            _context.Quests.Remove(quest);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Quest deleted.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Progress()
        {
            var user = await _userManager.GetUserAsync(User);
            var progress = await _context.QuestParticipants
                .Where(qp => qp.LearnerId == user.Id)
                .Include(qp => qp.Quest)
                .ToListAsync();
            return View(progress);
        }
    }
}
