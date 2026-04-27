using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Result
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public Exam Exam { get; set; } = null!;

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [Required]
        public double MarksObtained { get; set; }

        public string Remarks { get; set; } = string.Empty;

        public DateTime RecordedDate { get; set; } = DateTime.Now;
    }
}
