using ProjektZTPAI2.DTOs;

namespace ProjektZTPAI2.Services;

public interface IAdminService
{
    Task<List<AdminUserResponse>> GetAllUsersAsync();
    Task<List<AdminClassResponse>> GetAllClassesAsync();
    Task UpdateUserRoleAsync(int userId, int currentUserId, UpdateRoleRequest request);
    Task UpdateUserStatusAsync(int userId, int currentUserId, UpdateStatusRequest request);
}

