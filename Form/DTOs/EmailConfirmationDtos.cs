using System.ComponentModel.DataAnnotations;

namespace Form.DTOs
{
    public class SendEmailConfirmationDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ConfirmEmailDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;
    }
}
