using ProjektZTPAI2.DTOs;

namespace ProjektZTPAI2.Services;

public interface IAuthService
{
    Task<LoginResponse> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserProfileResponse> GetCurrentUserAsync(int userId);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task UpdateProfileAsync(int userId, UpdateProfileRequest request);

}

