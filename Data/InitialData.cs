using Microsoft.AspNetCore.Identity;
using Gamified_Educational_Database_Platform_.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamified_Educational_Database_Platform_.Data
{
    public static class InitialData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, ILogger logger)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                // Seed Roles
                string[] roleNames = { "Admin", "Instructor", "Learner" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                        logger.LogInformation($"Created role: {roleName}");
                    }
                }

                // Seed Admin User
                var adminEmail = "admin@giu.edu";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        Name = "Admin User",
                        Role = "Admin",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation($"Created admin user: {adminEmail}");
                    }
                }

                // Seed Sample Instructor
                var instructorEmail = "instructor@giu.edu";
                var instructorUser = await userManager.FindByEmailAsync(instructorEmail);
                if (instructorUser == null)
                {
                    instructorUser = new ApplicationUser
                    {
                        UserName = instructorEmail,
                        Email = instructorEmail,
                        Name = "John Smith",
                        Role = "Instructor",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(instructorUser, "Instructor123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(instructorUser, "Instructor");
                        logger.LogInformation($"Created instructor user: {instructorEmail}");
                    }
                }

                // Seed Sample Skills
                if (!context.Skills.Any())
                {
                    var skills = new List<Skill>
                    {
                        new Skill { SkillName = "Programming" },
                        new Skill { SkillName = "Database Design" },
                        new Skill { SkillName = "Web Development" },
                        new Skill { SkillName = "Problem Solving" },
                        new Skill { SkillName = "Project Management" }
                    };
                    context.Skills.AddRange(skills);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Created initial skills");
                }

                // Seed Sample Course
                if (!context.Courses.Any())
                {
                    var course = new Course
                    {
                        Title = "Introduction to Programming",
                        Description = "Learn the basics of programming with practical examples",
                        InstructorId = instructorUser.Id,
                        Instructor = instructorUser,
                        Modules = new List<Module>
                        {
                            new Module
                            {
                                Title = "Getting Started",
                                Description = "Introduction to programming concepts",
                                Difficulty = "Beginner",
                                Activities = new List<Activity>
                                {
                                    new Activity
                                    {
                                        Title = "First Program",
                                        ActivityType = "Exercise",
                                        InstructionDetails = "Write your first Hello World program"
                                    }
                                }
                            }
                        }
                    };
                    context.Courses.Add(course);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Created sample course");
                }

                // Seed Sample Quest
                if (!context.Quests.Any())
                {
                    var quest = new Quest
                    {
                        Title = "Team Programming Challenge",
                        Description = "Work together to solve programming challenges",
                        DifficultyLevel = "Intermediate",
                        Criteria = "Complete all challenges with passing tests",
                        MaxParticipants = 4,
                        Deadline = DateTime.Now.AddDays(14),
                        InstructorId = instructorUser.Id,
                        Instructor = instructorUser
                    };
                    context.Quests.Add(quest);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Created sample quest");
                }

                // Seed Sample Achievement Types
                if (!context.Achievements.Any())
                {
                    var achievement = new Achievement
                    {
                        Description = "Completed First Program",
                        Type = "Programming",
                        InstructorId = instructorUser.Id,
                        Instructor = instructorUser,
                        DateEarned = DateTime.Now
                    };
                    context.Achievements.Add(achievement);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Created sample achievement");
                }

                // Seed Sample Leaderboard
                if (!context.Leaderboards.Any())
                {
                    var leaderboard = new Leaderboard
                    {
                        Title = "Programming Champions",
                        Type = "Course",
                        Period = "Monthly"
                    };
                    context.Leaderboards.Add(leaderboard);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Created sample leaderboard");
                }
            }
        }
    }
}
