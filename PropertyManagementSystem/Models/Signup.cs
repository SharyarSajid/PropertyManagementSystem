using System.ComponentModel.DataAnnotations;
namespace PropertyManagementSystem.Models
{
    public class Signup
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "full name is required")]
        [StringLength(50, ErrorMessage = "full name must not exceed 50 characters")]
        [RegularExpression(@"^[A-Z][a-z]*((\s[A-Z][a-z]*)*)$", ErrorMessage = "each word's first letter must be capital.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "email is required")]
        [RegularExpression(@"^[a-z-0-9._%+-]+@(gmail\.com|yahoo\.com)$", ErrorMessage = "please enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "password is required")]
        [MinLength(5, ErrorMessage = "password must be at least 5 characters")]
        public string Password { get; set; }
    }

}

