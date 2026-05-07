using AutoMapper;
using CustomerManagement.Data;
using CustomerManagement.DTOs;
using CustomerManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CustomerManagement.Services  // Make sure this is CustomerManagement, not EcommercePlatform
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            ApplicationDbContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuthService> logger)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<bool> RegisterAsync(RegisterDto model)
        {
            try
            {
                // Check if username exists
                if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                    throw new Exception("Username already exists");

                // Check if email exists
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                    throw new Exception("Email already exists");

                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    FullName = model.FullName,
                    PasswordHash = HashPassword(model.Password),
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user");
                throw;
            }
        }

        public async Task<(bool Success, string Message, UserDto User)> LoginAsync(LoginDto model)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == model.Username || u.Email == model.Username);

                if (user == null)
                    return (false, "Invalid username or password", null);

                if (!user.IsActive)
                    return (false, "Your account is deactivated. Please contact administrator.", null);

                if (!VerifyPassword(model.Password, user.PasswordHash))
                    return (false, "Invalid username or password", null);

                // Update last login time
                user.LastLoginAt = DateTime.Now;
                await _context.SaveChangesAsync();

                // Set session
                var userDto = _mapper.Map<UserDto>(user);
                SetUserSession(userDto);

                return (true, "Login successful", userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in");
                return (false, "An error occurred during login", null);
            }
        }

        public Task LogoutAsync()
        {
            _httpContextAccessor.HttpContext.Session.Clear();
            return Task.CompletedTask;
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto model)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new Exception("User not found");

                if (!VerifyPassword(model.CurrentPassword, user.PasswordHash))
                    throw new Exception("Current password is incorrect");

                user.PasswordHash = HashPassword(model.NewPassword);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                throw;
            }
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        public async Task<bool> UpdateUserAsync(int userId, UserDto model)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.FullName = model.FullName;
                user.Email = model.Email;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user");
                return false;
            }
        }

        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            return !await _context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            return !await _context.Users.AnyAsync(u => u.Email == email);
        }

        public UserDto GetCurrentUser()
        {
            var userJson = _httpContextAccessor.HttpContext?.Session.GetString("CurrentUser");
            if (string.IsNullOrEmpty(userJson))
                return null;

            return JsonSerializer.Deserialize<UserDto>(userJson);
        }

        public bool IsAuthenticated()
        {
            return GetCurrentUser() != null;
        }

        public bool IsAdmin()
        {
            var user = GetCurrentUser();
            return user != null && user.Role == "Admin";
        }

        private void SetUserSession(UserDto user)
        {
            var userJson = JsonSerializer.Serialize(user);
            _httpContextAccessor.HttpContext.Session.SetString("CurrentUser", userJson);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }
    }
}