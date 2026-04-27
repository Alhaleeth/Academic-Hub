using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Notice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime PostedDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string TargetRole { get; set; } = "All"; // All, Admin, Staff, Student, Parent

        public bool IsPriority { get; set; } = false;

        public DateTime? ExpiryDate { get; set; }

        public string? AttachmentPath { get; set; } // Path to uploaded PDF
    }
}
