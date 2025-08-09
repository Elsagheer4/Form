using Form.Interfaces;

namespace Form.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        private readonly IConfiguration _config;

        public EmailSender(ILogger<EmailSender> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        public Task SendEmailConfirmationAsync(string email, string confirmationLink)
        {
            // TODO: Replace with SMTP/SendGrid integration
            _logger.LogInformation("Confirmation email to {Email}: {Link}", email, confirmationLink);
            return Task.CompletedTask;
        }
    }
}
