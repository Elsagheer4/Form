using Form.Data;
using Form.DTOs;
using Form.Interfaces;
using Form.Models;
using Microsoft.EntityFrameworkCore;

namespace Form.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IActivityService _activityService;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;

        public UserService(
            AppDbContext context,
            IActivityService activityService,
            IEmailSender emailSender,
            IConfiguration config)
        {
            _context = context;
            _activityService = activityService;
            _emailSender = emailSender;
            _config = config;
        }

        public async Task<User> RegisterAsync(UserDto userDto)
        {
            if (await EmailExistsAsync(userDto.Email))
                throw new InvalidOperationException("Email already exists");

            var age = CalculateAge(userDto.DateOfBirth);
            if (age < 13 || age > 120)
                throw new ArgumentException("Age must be between 13 and 120 years");

            var token = Guid.NewGuid().ToString("N");
            var expires = DateTimeOffset.UtcNow.AddHours(24);

            var user = new User
            {
                Email = userDto.Email,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                DateOfBirth = userDto.DateOfBirth,
                RequestedService = userDto.RequestedService,
                EmailConfirmed = false,
                EmailConfirmationToken = token,
                EmailConfirmationTokenExpiresAt = expires,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _activityService.LogAsync(user.Email, ActivityAction.Registered);

            var baseUrl = _config["App:PublicBaseUrl"] ?? "https://localhost:5001";
            var link = $"{baseUrl}/api/users/confirm-email?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}";

            await _emailSender.SendEmailConfirmationAsync(user.Email, link);
            await _activityService.LogAsync(user.Email, ActivityAction.EmailConfirmationSent);

            return user;
        }

        public async Task<User?> GetByEmailAsync(string email)
            => await _context.Users.FindAsync(email);

        public async Task<User> UpdateAsync(string email, UserUpdateDto updateDto)
        {
            var user = await GetByEmailAsync(email);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            if (!string.IsNullOrEmpty(updateDto.FirstName))
                user.FirstName = updateDto.FirstName;

            if (!string.IsNullOrEmpty(updateDto.LastName))
                user.LastName = updateDto.LastName;

            if (updateDto.DateOfBirth.HasValue)
            {
                var age = CalculateAge(updateDto.DateOfBirth.Value);
                if (age < 13 || age > 120)
                    throw new ArgumentException("Age must be between 13 and 120 years");
                user.DateOfBirth = updateDto.DateOfBirth.Value;
            }

            if (!string.IsNullOrEmpty(updateDto.RequestedService))
                user.RequestedService = updateDto.RequestedService;

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _activityService.LogAsync(user.Email, ActivityAction.ProfileUpdated);
            return user;
        }

        public async Task<bool> EmailExistsAsync(string email)
            => await _context.Users.AnyAsync(u => u.Email == email);

        public async Task<List<User>> GetAllAsync()
            => await _context.Users.OrderBy(u => u.CreatedAt).ToListAsync();

        public async Task DeleteAsync(string email)
        {
            var user = await GetByEmailAsync(email);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                await _activityService.LogAsync(email, ActivityAction.Deleted);
            }
        }

        public async Task<bool> ConfirmEmailAsync(string email, string token)
        {
            var user = await GetByEmailAsync(email);
            if (user == null) return false;

            if (user.EmailConfirmed) return true;

            if (string.IsNullOrWhiteSpace(user.EmailConfirmationToken) ||
                !string.Equals(user.EmailConfirmationToken, token, StringComparison.Ordinal) ||
                (user.EmailConfirmationTokenExpiresAt.HasValue &&
                 user.EmailConfirmationTokenExpiresAt.Value < DateTimeOffset.UtcNow))
            {
                return false;
            }

            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _activityService.LogAsync(user.Email, ActivityAction.EmailConfirmed);
            return true;
        }

        public async Task ResendConfirmationAsync(string email)
        {
            var user = await GetByEmailAsync(email);
            if (user == null) throw new KeyNotFoundException("User not found");
            if (user.EmailConfirmed) throw new InvalidOperationException("Email already confirmed");

            var token = Guid.NewGuid().ToString("N");
            var expires = DateTimeOffset.UtcNow.AddHours(24);

            user.EmailConfirmationToken = token;
            user.EmailConfirmationTokenExpiresAt = expires;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var baseUrl = _config["App:PublicBaseUrl"] ?? "https://localhost:5001";
            var link = $"{baseUrl}/api/users/confirm-email?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}";

            await _emailSender.SendEmailConfirmationAsync(user.Email, link);
            await _activityService.LogAsync(user.Email, ActivityAction.EmailConfirmationSent);
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
