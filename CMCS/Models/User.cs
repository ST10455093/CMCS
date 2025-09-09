using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        // Navigation property
        public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }

    public enum UserRole
    {
        Lecturer = 1,
        Coordinator = 2,
        Manager = 3
    }
}