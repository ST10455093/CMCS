using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Models
{
    public class SupportingDocument
    {
        public int Id { get; set; }

        [Required]
        public int ClaimId { get; set; }

        [Required]
        [StringLength(200)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [Required]
        [StringLength(100)]
        public string ContentType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadedDate { get; set; }

        // Navigation property
        [ForeignKey("ClaimId")]
        public virtual Claim Claim { get; set; }
    }
}