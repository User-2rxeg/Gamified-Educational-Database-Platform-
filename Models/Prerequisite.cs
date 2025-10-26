namespace Gamified_Educational_Database_Platform_.Models
{
    public class Prerequisite
    {
        public int PrerequisiteId { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public int RequiredCourseId { get; set; }
        public Course RequiredCourse { get; set; }
    }
}
