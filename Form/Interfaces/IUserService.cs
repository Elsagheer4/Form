using Form.DTOs;
using Form.Models;

namespace Form.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync(UserDto userDto);
        Task<User?> GetByEmailAsync(string email);
        Task<User> UpdateAsync(string email, UserUpdateDto updateDto);
        Task<bool> EmailExistsAsync(string email);
        Task<List<User>> GetAllAsync();
        Task DeleteAsync(string email);

        Task<bool> ConfirmEmailAsync(string email, string token);
        Task ResendConfirmationAsync(string email);
    }
}
