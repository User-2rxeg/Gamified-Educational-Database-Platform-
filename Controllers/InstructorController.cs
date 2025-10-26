using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Data;
using Gamified_Educational_Database_Platform_.Models;

namespace Gamified_Educational_Database_Platform_.Controllers
{
    [Authorize(Roles = "Instructor")]
    public class InstructorController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InstructorController> _logger;

        public InstructorController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<InstructorController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        // Dashboard for instructors
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var courses = await _context.Courses
                .Include(c => c.Modules)
                .Include(c => c.Enrollments)
                .Where(c => c.InstructorId == userId)
                .ToListAsync();

            return View(courses);
        }

        // List all learners with a specific skill
        public async Task<IActionResult> LearnersBySkill(string skillName)
        {
            var learners = await _context.LearnerSkills
                .Include(ls => ls.Learner)
                .Include(ls => ls.Skill)
                .Where(ls => ls.Skill.SkillName == skillName)
                .ToListAsync();

            return View(learners);
        }

        // Add new learning activity
        [HttpGet]
        public IActionResult AddActivity(int moduleId)
        {
            var activity = new Activity { ModuleId = moduleId };
            return View(activity);
        }

        [HttpPost]
        public async Task<IActionResult> AddActivity(Activity activity)
        {
            if (ModelState.IsValid)
            {
                _context.Activities.Add(activity);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Courses", new { id = activity.Module.CourseId });
            }
            return View(activity);
        }

        // Award achievement to learner
        [HttpGet]
        public IActionResult AwardAchievement(string learnerId)
        {
            var achievement = new Achievement { LearnerId = learnerId };
            return View(achievement);
        }

        [HttpPost]
        public async Task<IActionResult> AwardAchievement(Achievement achievement)
        {
            if (ModelState.IsValid)
            {
                achievement.InstructorId = _userManager.GetUserId(User);
                _context.Achievements.Add(achievement);
                await _context.SaveChangesAsync();

                // Send notification to learner
                var notification = new Notification
                {
                    UserId = achievement.LearnerId,
                    Message = $"You have earned a new achievement: {achievement.Type}",
                    UrgencyLevel = "Info"
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(achievement);
        }

        // View learners who earned a specific badge
        public async Task<IActionResult> LearnersByBadge(int badgeId)
        {
            var learners = await _context.Achievements
                .Include(a => a.Learner)
                .Where(a => a.Id == badgeId)
                .Select(a => a.Learner)
                .ToListAsync();

            return View(learners);
        }

        // Add learning path for learner
        [HttpGet]
        public IActionResult AddLearningPath(string learnerId)
        {
            var learningPath = new LearningPath { LearnerId = learnerId };
            return View(learningPath);
        }

        [HttpPost]
        public async Task<IActionResult> AddLearningPath(LearningPath learningPath)
        {
            if (ModelState.IsValid)
            {
                _context.LearningPaths.Add(learningPath);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(learningPath);
        }

        // View courses taken by a learner
        public async Task<IActionResult> LearnerCourses(string learnerId)
        {
            var courses = await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.LearnerId == learnerId)
                .Select(e => e.Course)
                .ToListAsync();

            return View(courses);
        }

        // Add collaborative quest
        [HttpGet]
        public IActionResult AddQuest()
        {
            return View(new Quest());
        }

        [HttpPost]
        public async Task<IActionResult> AddQuest(Quest quest)
        {
            if (ModelState.IsValid)
            {
                quest.InstructorId = _userManager.GetUserId(User);
                _context.Quests.Add(quest);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(quest);
        }

        // Update quest deadline
        [HttpPost]
        public async Task<IActionResult> UpdateQuestDeadline(int questId, DateTime deadline)
        {
            var quest = await _context.Quests.FindAsync(questId);
            if (quest != null)
            {
                quest.Deadline = deadline;
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // Update assessment grade
        [HttpPost]
        public async Task<IActionResult> UpdateGrade(int assessmentId, string learnerId, int points)
        {
            var score = await _context.AssessmentScores
                .FirstOrDefaultAsync(s => s.AssessmentId == assessmentId && s.LearnerId == learnerId);

            if (score == null)
            {
                score = new AssessmentScore
                {
                    AssessmentId = assessmentId,
                    LearnerId = learnerId,
                    Points = points
                };
                _context.AssessmentScores.Add(score);
            }
            else
            {
                score.Points = points;
            }

            await _context.SaveChangesAsync();

            // Send notification to learner
            var notification = new Notification
            {
                UserId = learnerId,
                Message = $"Your assessment score has been updated",
                UrgencyLevel = "Info"
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // Send assessment notification
        [HttpPost]
        public async Task<IActionResult> SendAssessmentNotification(int assessmentId)
        {
            var assessment = await _context.Assessments
                .Include(a => a.Module)
                .ThenInclude(m => m.Course)
                .FirstOrDefaultAsync(a => a.Id == assessmentId);

            if (assessment != null)
            {
                var enrolledLearners = await _context.Enrollments
                    .Where(e => e.CourseId == assessment.Module.CourseId)
                    .Select(e => e.LearnerId)
                    .ToListAsync();

                foreach (var learnerId in enrolledLearners)
                {
                    var notification = new Notification
                    {
                        UserId = learnerId,
                        Message = $"Upcoming assessment: {assessment.Title} due on {assessment.Deadline}",
                        UrgencyLevel = "Warning"
                    };
                    _context.Notifications.Add(notification);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // Define learning goal
        [HttpPost]
        public async Task<IActionResult> DefineGoal(Goal goal)
        {
            if (ModelState.IsValid)
            {
                _context.Goals.Add(goal);
                await _context.SaveChangesAsync();

                var notification = new Notification
                {
                    UserId = goal.LearnerId,
                    Message = $"New learning goal assigned: {goal.Description}",
                    UrgencyLevel = "Info"
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // View enrolled learners
        public async Task<IActionResult> EnrolledLearners(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Learner)
                .FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == userId);

            if (course == null)
            {
                return NotFound();
            }

            return View(course.Enrollments.Select(e => e.Learner).ToList());
        }

        // View last active time of discussion forum
        public async Task<IActionResult> ForumActivity(int forumId)
        {
            var lastActive = await _context.Posts
                .Where(p => p.ForumId == forumId)
                .OrderByDescending(p => p.Timestamp)
                .Select(p => p.Timestamp)
                .FirstOrDefaultAsync();

            return Json(new { lastActive });
        }

        // Get common emotional state
        public async Task<IActionResult> CommonEmotionalState()
        {
            var commonState = await _context.EmotionalFeedbacks
                .GroupBy(ef => ef.EmotionalState)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync();

            return Json(new { commonState });
        }

        // View modules by difficulty
        public async Task<IActionResult> ModulesByDifficulty(int courseId)
        {
            var modules = await _context.Modules
                .Where(m => m.CourseId == courseId)
                .OrderBy(m => m.Difficulty)
                .ToListAsync();

            return View(modules);
        }

        // Get learner's highest proficiency skill
        public async Task<IActionResult> HighestProficiencySkill(string learnerId)
        {
            var skill = await _context.LearnerSkills
                .Include(ls => ls.Skill)
                .Where(ls => ls.LearnerId == learnerId)
                .OrderByDescending(ls => ls.ProficiencyLevel)
                .Select(ls => ls.Skill)
                .FirstOrDefaultAsync();

            return Json(new { skill?.SkillName });
        }

        // Update learner's skill proficiency
        [HttpPost]
        public async Task<IActionResult> UpdateProficiency(string learnerId, int skillId, string level)
        {
            var learnerSkill = await _context.LearnerSkills
                .FirstOrDefaultAsync(ls => ls.LearnerId == learnerId && ls.SkillId == skillId);

            if (learnerSkill != null)
            {
                learnerSkill.ProficiencyLevel = level;
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // View assessment analytics
        public async Task<IActionResult> AssessmentAnalytics(int courseId, int moduleId)
        {
            var scores = await _context.AssessmentScores
                .Include(s => s.Assessment)
                .Where(s => s.Assessment.ModuleId == moduleId)
                .GroupBy(s => s.AssessmentId)
                .Select(g => new
                {
                    AssessmentTitle = g.First().Assessment.Title,
                    AverageScore = g.Average(s => s.Points),
                    MaxScore = g.Max(s => s.Points),
                    MinScore = g.Min(s => s.Points)
                })
                .ToListAsync();

            return View(scores);
        }
    }
}
