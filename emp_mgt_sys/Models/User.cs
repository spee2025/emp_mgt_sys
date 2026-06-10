using System.ComponentModel.DataAnnotations;

namespace emp_mgt_sys.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required, StringLength(20)]
        public string Role { get; set; } = "User"; // Admin or User
        public bool IsActive { get; set; } = true;
    }
}
