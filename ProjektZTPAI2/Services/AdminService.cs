using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Exceptions;

namespace ProjektZTPAI2.Services;

public class AdminService : IAdminService
{
    private readonly IMemoRiseDbContext _context;

    public AdminService(IMemoRiseDbContext context)
    {
        _context = context;
    }

    public async Task<List<AdminUserResponse>> GetAllUsersAsync()
    {
        return await _context.Users
            .OrderBy(u => u.Id)
            .Select(u => new AdminUserResponse(u.Id, u.FirstName, u.LastName, u.Email, u.Role, u.Enabled, u.Bio))
            .ToListAsync();
    }

    public async Task<List<AdminClassResponse>> GetAllClassesAsync()
    {
        return await _context.Classes
            .Include(c => c.Teacher)
            .OrderBy(c => c.Id)
            .Select(c => new AdminClassResponse(c.Id, c.Name, c.Description, c.TeacherId,
                c.Teacher.FirstName + " " + c.Teacher.LastName,
                c.JoinCode, c.Language, c.CreatedAt))
            .ToListAsync();
    }

    public async Task UpdateUserRoleAsync(int userId, int currentUserId, UpdateRoleRequest request)
    {
        if (userId == currentUserId)
            throw new ForbiddenException("FORBIDDEN", "Nie możesz zmienić własnej roli");

        var user = await _context.Users.FindAsync(userId)
                   ?? throw new NotFoundException("NOT_FOUND", "Użytkownik nie istnieje");

        user.Role = request.Role;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserStatusAsync(int userId, int currentUserId, UpdateStatusRequest request)
    {
        if (userId == currentUserId)
            throw new ForbiddenException("FORBIDDEN", "Nie możesz zablokować własnego konta");

        var user = await _context.Users.FindAsync(userId)
                   ?? throw new NotFoundException("NOT_FOUND", "Użytkownik nie istnieje");

        user.Enabled = request.Enabled;
        await _context.SaveChangesAsync();
    }

}

