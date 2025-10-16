using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Models
{
    public class User
    {
        [Key]
        [Required]
        public string Email { get; set; } // Email as the primary key

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }
}
