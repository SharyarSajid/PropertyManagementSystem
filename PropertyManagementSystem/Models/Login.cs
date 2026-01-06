using System.ComponentModel.DataAnnotations;

namespace PropertyManagementSystem.Models
{
    public class Login
    {
        [Required(ErrorMessage = "email is required")]
        [RegularExpression(@"^[a-z-0-9._%+-]+@(gmail\.com|yahoo\.com)$", ErrorMessage = "please enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "password is required")]
        [MinLength(5, ErrorMessage = "password must be at least 5 characters")]
        public string Password { get; set; }
    }
}


