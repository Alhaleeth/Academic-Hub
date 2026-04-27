using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class Timetable
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;

        [Required]
        public int StaffId { get; set; }

        [ForeignKey("StaffId")]
        public Staff Staff { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday...

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNo { get; set; } = string.Empty;

        // Optionally link to Semester/Department if needed for filtering
        // But CourseId already implies Department.
    }
}
