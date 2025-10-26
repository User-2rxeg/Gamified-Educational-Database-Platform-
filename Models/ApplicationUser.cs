using Microsoft.AspNetCore.Identity;

namespace Gamified_Educational_Database_Platform_.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public string Role { get; set; } // Learner, Instructor, Admin
        public string ProfilePicturePath { get; set; }
    }
}
