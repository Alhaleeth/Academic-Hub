using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty; // e.g. Midterm 1, Semester End

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Required]
        public DateTime ExamDate { get; set; }

        [StringLength(50)]
        public string Duration { get; set; } = "3 Hours";

        public string? Syllabus { get; set; }

        public int MaxMarks { get; set; } = 100;
    }
}
