using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeManagementSystem.Models
{
    public class DocumentRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty; // TC, Bonafide, Transcript, etc.

        [Required]
        public string Reason { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Verified, Approved, Rejected, Completed

        public string? AdminComments { get; set; }

        public string? FileUrl { get; set; } // Path to the digitally signed PDF

        public DateTime? ProcessedDate { get; set; }
    }
}
