using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Models;
using Gamified_Educational_Database_Platform_.Data;
using Gamified_Educational_Database_Platform_.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace Gamified_Educational_Database_Platform_.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _environment;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment environment,
            ApplicationDbContext context,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, 
                    model.RememberMe, lockoutOnFailure: true);
                
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    return RedirectToLocal(returnUrl);
                }
                
                if (result.RequiresTwoFactor)
                {
                    return RedirectToAction("LoginWith2fa", new { returnUrl, model.RememberMe });
                }
                
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return View("Lockout");
                }
                
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Name = $"{model.FirstName} {model.LastName}",
                    Role = model.Role,
                    ProfilePicturePath = "/images/default-avatar.png"
                };

                if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.ProfilePicture.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    await using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfilePicture.CopyToAsync(fileStream);
                    }

                    user.ProfilePicturePath = $"/uploads/profiles/{uniqueFileName}";
                }

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    await _userManager.AddToRoleAsync(user, model.Role);

                    var profile = new Profile
                    {
                        LearnerId = user.Id,
                        PreferredContentType = "Not Set",
                        EmotionalState = "Neutral",
                        PersonalityType = "Not Set"
                    };

                    await _context.Profiles.AddAsync(profile);

                    if (model.Role == "Learner")
                    {
                        await InitializeLearnerData(user.Id);
                    }

                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction(nameof(ProfileController.Index), "Profile");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        private async Task InitializeLearnerData(string learnerId)
        {
            var defaultSkills = new List<LearnerSkill>
            {
                new() { LearnerId = learnerId, SkillName = "Programming", ProficiencyLevel = "Beginner" },
                new() { LearnerId = learnerId, SkillName = "Problem Solving", ProficiencyLevel = "Beginner" }
            };
            await _context.LearnerSkills.AddRangeAsync(defaultSkills);

            var defaultGoal = new Goal
            {
                LearnerId = learnerId,
                Description = "Complete first course",
                Status = "Active",
                Deadline = DateTime.Now.AddMonths(1)
            };
            await _context.Goals.AddAsync(defaultGoal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveInstructor(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["Error"] = "Instructor not found.";
                return RedirectToAction("Index", "Admin");
            }

            if (await _userManager.IsInRoleAsync(user, "Instructor"))
            {
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    _logger.LogInformation($"Admin removed instructor account: {id}");
                    TempData["Success"] = "Instructor account removed successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to remove instructor account.";
                }
            }
            else
            {
                TempData["Error"] = "User is not an instructor.";
            }

            return RedirectToAction("Index", "Admin");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteAccount(string learnerId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            if (user.Id != learnerId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var learner = await _userManager.FindByIdAsync(learnerId);
            if (learner != null)
            {
                // Remove profile picture if exists
                if (!string.IsNullOrEmpty(learner.ProfilePicturePath) && 
                    learner.ProfilePicturePath != "/images/default-avatar.png")
                {
                    var filePath = Path.Combine(_environment.WebRootPath, 
                        learner.ProfilePicturePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                var result = await _userManager.DeleteAsync(learner);
                if (result.Succeeded)
                {
                    if (user.Id == learnerId)
                    {
                        await _signInManager.SignOutAsync();
                    }
                    _logger.LogInformation($"Account deleted for user: {learnerId}");
                    TempData["Success"] = "Account deleted successfully.";
                    return RedirectToAction("Index", "Home");
                }
            }

            TempData["Error"] = "Failed to delete account.";
            return RedirectToAction("Index", "Profile");
        }
    }
}
