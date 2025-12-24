using System.ComponentModel.DataAnnotations;
using StudyTracker.Models;

namespace StudyTracker.ViewModels
{
    public class RegisterVm
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        public UserRole Role { get; set; } = UserRole.Student;
    }
}