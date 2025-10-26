using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Gamified_Educational_Database_Platform_.Models;

namespace Gamified_Educational_Database_Platform_.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Achievement> Achievements { get; set; } = null!;
        public DbSet<Activity> Activities { get; set; } = null!;
        public DbSet<Assessment> Assessments { get; set; } = null!;
        public DbSet<AssessmentScore> AssessmentScores { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<DiscussionForum> DiscussionForums { get; set; } = null!;
        public DbSet<EmotionalFeedback> EmotionalFeedbacks { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<Goal> Goals { get; set; } = null!;
        public DbSet<InteractionLog> InteractionLogs { get; set; } = null!;
        public DbSet<Leaderboard> Leaderboards { get; set; } = null!;
        public DbSet<LeaderboardEntry> LeaderboardEntries { get; set; } = null!;
        public DbSet<LearnerSkill> LearnerSkills { get; set; } = null!;
        public DbSet<LearningPath> LearningPaths { get; set; } = null!;
        public DbSet<Module> Modules { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<Post> Posts { get; set; } = null!;
        public DbSet<Prerequisite> Prerequisites { get; set; } = null!;
        public DbSet<Profile> Profiles { get; set; } = null!;
        public DbSet<Quest> Quests { get; set; } = null!;
        public DbSet<QuestParticipant> QuestParticipants { get; set; } = null!;
        public DbSet<Reward> Rewards { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<SkillProgress> SkillProgress { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite keys
            modelBuilder.Entity<QuestParticipant>()
                .HasKey(qp => new { qp.QuestId, qp.LearnerId });

            modelBuilder.Entity<AssessmentScore>()
                .HasKey(a => new { a.AssessmentId, a.LearnerId });

            modelBuilder.Entity<LeaderboardEntry>()
                .HasKey(le => new { le.LeaderboardId, le.UserId });

            modelBuilder.Entity<LearnerSkill>()
                .HasKey(ls => new { ls.LearnerId, ls.SkillId });

            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.LearnerId, e.CourseId });

            modelBuilder.Entity<Prerequisite>()
                .HasKey(p => new { p.CourseId, p.RequiredCourseId });

            // Configure relationships
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany()
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Quest>()
                .HasOne(q => q.Instructor)
                .WithMany()
                .HasForeignKey(q => q.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Achievement>()
                .HasOne(a => a.Instructor)
                .WithMany()
                .HasForeignKey(a => a.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Add any additional model configurations here
        }
    }
}
