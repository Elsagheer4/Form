using Form.Models;

namespace Form.Interfaces
{
    public interface IActivityService
    {
        Task LogAsync(string userEmail, ActivityAction action, string? details = null);
    }
}
