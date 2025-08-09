using Form.Data;
using Form.Interfaces;
using Form.Models;

namespace Form.Services
{
    public class ActivityService : IActivityService
    {
        private readonly AppDbContext _context;

        public ActivityService(AppDbContext context) => _context = context;

        public async Task LogAsync(string userEmail, ActivityAction action, string? details = null)
        {
            _context.Activities.Add(new Activity
            {
                UserEmail = userEmail,
                Action = action,
                ActionAt = DateTimeOffset.UtcNow,
                Details = details
            });
            await _context.SaveChangesAsync();
        }
    }
}
