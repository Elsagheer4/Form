using System.ComponentModel.DataAnnotations;

namespace Form.Models
{
    public class User
    {
        [Key]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, MaxLength(100)]
        public string RequestedService { get; set; } = string.Empty;

        public bool EmailConfirmed { get; set; } = false;

        [MaxLength(200)]
        public string? EmailConfirmationToken { get; set; }

        public DateTimeOffset? EmailConfirmationTokenExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Activity> Activities { get; set; } = new List<Activity>();
    }
}
