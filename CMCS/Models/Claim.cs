using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string ClaimNumber { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Period { get; set; }

        [Required]
        [Range(1, 200)]
        public int Hours { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 10000)]
        public decimal HourlyRate { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalAmount => Hours * HourlyRate;

        [Required]
        public ClaimStatus Status { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public DateTime SubmittedDate { get; set; }

        public DateTime? ReviewedDate { get; set; }

        public int? ReviewedBy { get; set; }

        public string ReviewComments { get; set; }

        // Navigation properties
        [ForeignKey("LecturerId")]
        public virtual User Lecturer { get; set; }

        [ForeignKey("ReviewedBy")]
        public virtual User ReviewedByUser { get; set; }

        public virtual ICollection<SupportingDocument> Documents { get; set; } = new List<SupportingDocument>();
    }

    public enum ClaimStatus
    {
        Pending = 1,
        UnderReview = 2,
        Approved = 3,
        Rejected = 4
    }
}