namespace Form.Interfaces
{
    public interface IEmailSender
    {
        Task SendEmailConfirmationAsync(string email, string confirmationLink);
    }
}
