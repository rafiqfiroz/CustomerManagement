using CustomerManagement.DTOs;

namespace CustomerManagement.Services  // Make sure this is CustomerManagement, not EcommercePlatform
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto model);
        Task<(bool Success, string Message, UserDto User)> LoginAsync(LoginDto model);
        Task LogoutAsync();
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto model);
        Task<UserDto> GetUserByIdAsync(int id);
        Task<bool> UpdateUserAsync(int userId, UserDto model);
        Task<bool> IsUsernameAvailableAsync(string username);
        Task<bool> IsEmailAvailableAsync(string email);
        UserDto GetCurrentUser();
        bool IsAuthenticated();
        bool IsAdmin();
    }
}