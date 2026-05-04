using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Services;

namespace ProjektZTPAI2.Controllers;

[Route("api/classes")]
[Authorize]
public class ClassesController : BaseApiController
{
    private readonly IClassService _classService;

    public ClassesController(IClassService classService)
    {
        _classService = classService;
    }

    [HttpGet]
    public async Task<IActionResult> GetClasses()
    {
        var result = await _classService.GetClassesAsync(GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<ClassResponse>>(true, result, null));
    }

    [HttpPost]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> CreateClass([FromBody] CreateClassRequest request)
    {
        var result = await _classService.CreateClassAsync(GetUserId(), request);
        return StatusCode(201, new ApiResponse<ClassResponse>(true, result, null));
    }

    [HttpGet("{classId:int}")]
    public async Task<IActionResult> GetClass(int classId)
    {
        var result = await _classService.GetClassByIdAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<ClassResponse>(true, result, null));
    }

    [HttpDelete("{classId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> DeleteClass(int classId)
    {
        await _classService.DeleteClassAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Klasa została usunięta" }, null));
    }

    [HttpPost("join")]
    [Authorize(Roles = "student")]
    public async Task<IActionResult> JoinClass([FromBody] JoinClassRequest request)
    {
        var result = await _classService.JoinClassAsync(GetUserId(), request);
        return Ok(new ApiResponse<object>(true, new { message = "Dołączono do klasy", @class = result }, null));
    }

    [HttpGet("{classId:int}/members")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> GetMembers(int classId)
    {
        var result = await _classService.GetMembersAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<ClassMemberResponse>>(true, result, null));
    }

    [HttpDelete("{classId:int}/members/{studentId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> RemoveMember(int classId, int studentId)
    {
        await _classService.RemoveMemberAsync(classId, studentId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Członek został usunięty z klasy" }, null));
    }

    [HttpGet("{classId:int}/tasks")]
    public async Task<IActionResult> GetTasks(int classId)
    {
        var result = await _classService.GetTasksAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<TaskResponse>>(true, result, null));
    }

    [HttpPost("{classId:int}/tasks")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> CreateTask(int classId, [FromBody] CreateTaskRequest request)
    {
        var result = await _classService.CreateTaskAsync(classId, GetUserId(), GetUserRole(), request);
        return StatusCode(201, new ApiResponse<TaskResponse>(true, result, null));
    }

    [HttpDelete("{classId:int}/tasks/{taskId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> DeleteTask(int classId, int taskId)
    {
        await _classService.DeleteTaskAsync(classId, taskId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Zadanie zostało usunięte" }, null));
    }

    [HttpGet("{classId:int}/student-progress")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> GetStudentProgress(int classId)
    {
        var result = await _classService.GetStudentProgressAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<StudentProgressResponse>>(true, result, null));
    }
}

