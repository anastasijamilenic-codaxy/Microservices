using System.ComponentModel.DataAnnotations;

namespace Users.Models
{
    public class User
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public UserStatus Status { get; set; }
    }
}
