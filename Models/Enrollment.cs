namespace Gamified_Educational_Database_Platform_.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public string LearnerId { get; set; }
        public ApplicationUser Learner { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool Completed { get; set; }
    }
}
