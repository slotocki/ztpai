using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Services;

namespace ProjektZTPAI2.Controllers;

[Route("api/admin")]
[Authorize(Roles = "admin")]
public class AdminController : BaseApiController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _adminService.GetAllUsersAsync();
        return Ok(new ApiResponse<List<AdminUserResponse>>(true, result, null));
    }

    [HttpGet("classes")]
    public async Task<IActionResult> GetClasses()
    {
        var result = await _adminService.GetAllClassesAsync();
        return Ok(new ApiResponse<List<AdminClassResponse>>(true, result, null));
    }

    [HttpPut("users/{userId:int}/role")]
    public async Task<IActionResult> UpdateRole(int userId, [FromBody] UpdateRoleRequest request)
    {
        await _adminService.UpdateUserRoleAsync(userId, GetUserId(), request);
        return Ok(new ApiResponse<object>(true, new { message = "Rola została zmieniona" }, null));
    }

    [HttpPut("users/{userId:int}/status")]
    public async Task<IActionResult> UpdateStatus(int userId, [FromBody] UpdateStatusRequest request)
    {
        await _adminService.UpdateUserStatusAsync(userId, GetUserId(), request);
        return Ok(new ApiResponse<object>(true, new { message = "Status został zmieniony" }, null));
    }
}

