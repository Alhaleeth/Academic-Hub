using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        
        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Required]
        public int StaffId { get; set; }

        [ForeignKey("StaffId")]
        public Staff Staff { get; set; } = null!;

        public int? TimetableId { get; set; } // Optional for legacy, but needed for specific hour tracking
        [ForeignKey("TimetableId")]
        public Timetable? Timetable { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Present"; // Present, Absent, Excused
    }
}
