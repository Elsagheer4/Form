namespace Form.Models
{
    public enum ActivityAction
    {
        Registered = 0,
        ProfileUpdated = 1,
        Deleted = 2,
        EmailConfirmationSent = 3,
        EmailConfirmed = 4,
        LoginAttempt = 5
    }

    public class Activity
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public ActivityAction Action { get; set; }

        public DateTimeOffset ActionAt { get; set; } = DateTimeOffset.UtcNow;

        public string? Details { get; set; }

        public User? User { get; set; }
    }
}
