using System.Collections.Generic;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string InstructorId { get; set; } // FK to ApplicationUser
        public ApplicationUser Instructor { get; set; }
        public ICollection<Module> Modules { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Prerequisite> Prerequisites { get; set; }
    }
}
