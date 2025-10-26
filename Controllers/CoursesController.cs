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
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var enrolledCourses = await _context.Enrollments
                .Where(e => e.LearnerId == user.Id)
                .Include(e => e.Course)
                .Select(e => e.Course)
                .ToListAsync();
            return View(enrolledCourses);
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Modules)
                .ThenInclude(m => m.Activities)
                .FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            // Check prerequisites
            var course = await _context.Courses.FindAsync(courseId);
            var prereqs = await _context.Prerequisites
                .Where(p => p.CourseId == courseId)
                .Include(p => p.RequiredCourse)
                .ToListAsync();
            bool canEnroll = true;
            foreach (var prereq in prereqs)
            {
                var completed = await _context.Enrollments
                    .AnyAsync(e => e.LearnerId == user.Id && e.CourseId == prereq.RequiredCourseId && e.Completed);
                if (!completed) canEnroll = false;
            }
            if (!canEnroll)
            {
                TempData["Error"] = "Prerequisites not completed.";
                return RedirectToAction("Index");
            }
            var enrollment = new Enrollment { LearnerId = user.Id, CourseId = courseId, EnrollmentDate = DateTime.Now };
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Enrolled successfully.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(Course course)
        {
            var user = await _userManager.GetUserAsync(User);
            course.InstructorId = user.Id;
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Course created.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            var hasEnrollments = await _context.Enrollments.AnyAsync(e => e.CourseId == id);
            if (hasEnrollments)
            {
                TempData["Error"] = "Cannot delete course with enrolled students.";
                return RedirectToAction("Index");
            }
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Course deleted.";
            return RedirectToAction("Index");
        }

        // Other actions for modules, activities
    }
}
