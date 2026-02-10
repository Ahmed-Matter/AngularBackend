using System.ComponentModel.DataAnnotations;

namespace HydrationAngular.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; } // store hashed passwords

        [MaxLength(20)]
        public string Role { get; set; } = "User"; // simple RBAC
    }
}
