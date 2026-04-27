using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? HeadOfDepartment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property for courses
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
