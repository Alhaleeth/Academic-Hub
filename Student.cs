using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string AdmissionNumber { get; set; } = string.Empty; // Unique ID (e.g. 2026-CS-001)

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty; // Male, Female, Other

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(255)]
        public string Address { get; set; } = string.Empty;

        // Academic Info
        
        [DataType(DataType.Date)]
        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; } = null!;

        public int CurrentSemester { get; set; } = 1;

        // Link to Identity User (For login)
        public string? ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }

        // Future Proofing
        public bool IsActive { get; set; } = true;

        [StringLength(255)]
        public string? ProfilePhotoPath { get; set; }
    }
}
