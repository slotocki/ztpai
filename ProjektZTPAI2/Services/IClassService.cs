using ProjektZTPAI2.DTOs;

namespace ProjektZTPAI2.Services;

public interface IClassService
{
    Task<List<ClassResponse>> GetClassesAsync(int userId, string role);
    Task<ClassResponse> GetClassByIdAsync(int classId, int userId, string role);
    Task<ClassResponse> CreateClassAsync(int teacherId, CreateClassRequest request);
    Task DeleteClassAsync(int classId, int userId, string role);
    Task<ClassResponse> JoinClassAsync(int studentId, JoinClassRequest request);
    Task<List<ClassMemberResponse>> GetMembersAsync(int classId, int userId, string role);
    Task RemoveMemberAsync(int classId, int studentId, int userId, string role);
    Task<List<TaskResponse>> GetTasksAsync(int classId, int userId, string role);
    Task<TaskResponse> CreateTaskAsync(int classId, int userId, string role, CreateTaskRequest request);
    Task DeleteTaskAsync(int classId, int taskId, int userId, string role);
    Task<List<StudentProgressResponse>> GetStudentProgressAsync(int classId, int userId, string role);
}

