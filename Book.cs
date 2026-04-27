using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(13)]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = "General";

        [Required]
        public int CopiesAvailable { get; set; } = 1;

        public int TotalCopies { get; set; } = 1;
    }
}
