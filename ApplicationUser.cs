using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // "Admin", "Staff", "Student", "Parent"
        [Required]
        public string Role { get; set; } = "Student";

        public int? DepartmentId { get; set; } // Nullable as Admin doesn't belong to a dept

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
