using Form.Data;
using Form.DTOs;
using Form.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Form.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService) => _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            try
            {
                var user = await _userService.RegisterAsync(userDto);
                return Ok(new { message = "User registered successfully", user });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("send-confirmation")]
        public async Task<IActionResult> SendConfirmation([FromBody] SendEmailConfirmationDto dto)
        {
            try
            {
                await _userService.ResendConfirmationAsync(dto.Email);
                return Ok(new { message = "Confirmation email sent" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            var ok = await _userService.ConfirmEmailAsync(email, token);
            if (!ok) return BadRequest(new { message = "Invalid or expired token" });
            return Ok(new { message = "Email confirmed successfully" });
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var user = await _userService.GetByEmailAsync(email);
            if (user == null) return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpGet("exists/{email}")]
        public async Task<IActionResult> CheckEmail(string email)
        {
            var exists = await _userService.EmailExistsAsync(email);
            return Ok(new { exists });
        }

        [HttpPut("{email}")]
        public async Task<IActionResult> Update(string email, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                var user = await _userService.UpdateAsync(email, updateDto);
                return Ok(new { message = "User updated successfully", user });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpDelete("{email}")]
        public async Task<IActionResult> Delete(string email)
        {
            await _userService.DeleteAsync(email);
            return Ok(new { message = "User deleted successfully" });
        }

        [HttpGet("{email}/activities")]
        public async Task<IActionResult> GetActivities([FromServices] AppDbContext db, string email)
        {
            var exists = await _userService.EmailExistsAsync(email);
            if (!exists) return NotFound(new { message = "User not found" });

            var items = await db.Activities
                .Where(a => a.UserEmail == email)
                .OrderByDescending(a => a.ActionAt)
                .ToListAsync();

            return Ok(items);
        }
    }
}
