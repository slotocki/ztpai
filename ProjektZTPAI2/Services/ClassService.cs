using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Entities;
using ProjektZTPAI2.Exceptions;

namespace ProjektZTPAI2.Services;

public class ClassService : IClassService
{
    private readonly IMemoRiseDbContext _context;

    public ClassService(IMemoRiseDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClassResponse>> GetClassesAsync(int userId, string role)
    {
        IQueryable<SchoolClass> query;

        if (role == "teacher")
        {
            query = _context.Classes.Where(c => c.TeacherId == userId);
        }
        else if (role == "student")
        {
            query = _context.Classes
                .Where(c => c.Members.Any(m => m.StudentId == userId));
        }
        else if (role == "admin")
        {
            query = _context.Classes;
        }
        else
        {
            return [];
        }

        return await query
            .Include(c => c.Teacher)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new ClassResponse(c.Id, c.TeacherId, c.Teacher.FirstName + " " + c.Teacher.LastName, c.Name, c.Description, c.JoinCode, c.Language, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<ClassResponse> GetClassByIdAsync(int classId, int userId, string role)
    {
        var schoolClass = await _context.Classes
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(c => c.Id == classId)
            ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        await EnsureAccess(classId, userId, role);

        return new ClassResponse(schoolClass.Id, schoolClass.TeacherId,
            schoolClass.Teacher.FirstName + " " + schoolClass.Teacher.LastName,
            schoolClass.Name, schoolClass.Description, schoolClass.JoinCode, schoolClass.Language, schoolClass.CreatedAt);
    }

    public async Task<ClassResponse> CreateClassAsync(int teacherId, CreateClassRequest request)
    {
        var joinCode = GenerateJoinCode();

        var schoolClass = new SchoolClass
        {
            TeacherId = teacherId,
            Name = request.Name,
            Description = request.Description,
            JoinCode = joinCode,
            Language = request.Language,
            CreatedAt = DateTime.UtcNow
        };

        _context.Classes.Add(schoolClass);
        await _context.SaveChangesAsync();

        var teacher = await _context.Users.FindAsync(teacherId);

        return new ClassResponse(schoolClass.Id, schoolClass.TeacherId,
            teacher != null ? teacher.FirstName + " " + teacher.LastName : null,
            schoolClass.Name, schoolClass.Description, schoolClass.JoinCode, schoolClass.Language, schoolClass.CreatedAt);
    }

    public async Task DeleteClassAsync(int classId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && schoolClass.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do usunięcia klasy");

        _context.Classes.Remove(schoolClass);
        await _context.SaveChangesAsync();
    }

    public async Task<ClassResponse> JoinClassAsync(int studentId, JoinClassRequest request)
    {
        var joinCode = request.JoinCode.ToUpper().Trim();

        var schoolClass = await _context.Classes
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(c => c.JoinCode == joinCode)
            ?? throw new NotFoundException("CLASS_NOT_FOUND", "Nie znaleziono klasy o podanym kodzie");

        var alreadyMember = await _context.ClassMembers
            .AnyAsync(cm => cm.ClassId == schoolClass.Id && cm.StudentId == studentId);

        if (alreadyMember)
            throw new ConflictException("ALREADY_MEMBER", "Już należysz do tej klasy");

        _context.ClassMembers.Add(new ClassMember
        {
            ClassId = schoolClass.Id,
            StudentId = studentId,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return new ClassResponse(schoolClass.Id, schoolClass.TeacherId,
            schoolClass.Teacher.FirstName + " " + schoolClass.Teacher.LastName,
            schoolClass.Name, schoolClass.Description, schoolClass.JoinCode, schoolClass.Language, schoolClass.CreatedAt);
    }

    public async Task<List<ClassMemberResponse>> GetMembersAsync(int classId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do przeglądania członków");

        return await _context.ClassMembers
            .Where(cm => cm.ClassId == classId)
            .Include(cm => cm.Student)
            .Select(cm => new ClassMemberResponse(cm.Id, cm.StudentId, cm.Student.FirstName, cm.Student.LastName, cm.Student.Email, cm.JoinedAt))
            .ToListAsync();
    }

    public async Task RemoveMemberAsync(int classId, int studentId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień");

        var member = await _context.ClassMembers
            .FirstOrDefaultAsync(cm => cm.ClassId == classId && cm.StudentId == studentId)
            ?? throw new NotFoundException("NOT_FOUND", "Członek nie istnieje");

        _context.ClassMembers.Remove(member);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TaskResponse>> GetTasksAsync(int classId, int userId, string role)
    {
        await EnsureAccess(classId, userId, role);

        return await _context.Tasks
            .Where(t => t.ClassId == classId)
            .Include(t => t.Deck)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskResponse(t.Id, t.ClassId, t.DeckId, t.Deck != null ? t.Deck.Title : null, t.Title, t.Description, t.DueDate, t.CreatedAt))
            .ToListAsync();
    }

    public async Task<TaskResponse> CreateTaskAsync(int classId, int userId, string role, CreateTaskRequest request)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do tworzenia zadań");

        var task = new TaskEntity
        {
            ClassId = classId,
            DeckId = request.DeckId,
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate.HasValue
                ? DateTime.SpecifyKind(request.DueDate.Value, DateTimeKind.Utc)
                : null,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        string? deckTitle = null;
        if (task.DeckId.HasValue)
        {
            var deck = await _context.Decks.FindAsync(task.DeckId.Value);
            deckTitle = deck?.Title;
        }

        return new TaskResponse(task.Id, task.ClassId, task.DeckId, deckTitle, task.Title, task.Description, task.DueDate, task.CreatedAt);
    }

    public async Task DeleteTaskAsync(int classId, int taskId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && schoolClass.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do usuwania zadań");

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ClassId == classId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zadanie nie istnieje");

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    public async Task<List<StudentProgressResponse>> GetStudentProgressAsync(int classId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień");

        var members = await _context.ClassMembers
            .Where(cm => cm.ClassId == classId)
            .Include(cm => cm.Student)
            .ToListAsync();

        var deckIds = await _context.ClassDecks
            .Where(cd => cd.ClassId == classId)
            .Select(cd => cd.DeckId)
            .ToListAsync();

        var decks = await _context.Decks
            .Where(d => deckIds.Contains(d.Id))
            .Select(d => new { d.Id, d.Title, TotalCards = d.Cards.Count })
            .ToListAsync();

        var progresses = await _context.Progresses
            .Where(p => members.Select(m => m.StudentId).Contains(p.UserId))
            .Where(p => _context.Cards.Where(c => deckIds.Contains(c.DeckId)).Select(c => c.Id).Contains(p.CardId))
            .Select(p => new { p.UserId, p.CardId, p.Status })
            .ToListAsync();

        var result = new List<StudentProgressResponse>();

        foreach (var member in members)
        {
            var studentDecks = new List<StudentDeckProgress>();
            foreach (var deck in decks)
            {
                var deckCardIds = await _context.Cards
                    .Where(c => c.DeckId == deck.Id)
                    .Select(c => c.Id)
                    .ToListAsync();

                var known = progresses.Count(p => p.UserId == member.StudentId && deckCardIds.Contains(p.CardId) && p.Status == "known");
                var learning = progresses.Count(p => p.UserId == member.StudentId && deckCardIds.Contains(p.CardId) && p.Status == "learning");
                var progress = deck.TotalCards > 0 ? Math.Round((double)known / deck.TotalCards * 100, 1) : 0;

                studentDecks.Add(new StudentDeckProgress(deck.Id, deck.Title, deck.TotalCards, known, learning, progress));
            }

            result.Add(new StudentProgressResponse(
                member.StudentId,
                $"{member.Student.FirstName} {member.Student.LastName}",
                member.Student.Email,
                studentDecks
            ));
        }

        return result;
    }

    private async Task EnsureAccess(int classId, int userId, string role)
    {
        if (role == "admin") return;

        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role == "teacher" && schoolClass.TeacherId == userId) return;

        var isMember = await _context.ClassMembers.AnyAsync(cm => cm.ClassId == classId && cm.StudentId == userId);
        if (!isMember)
            throw new ForbiddenException("FORBIDDEN", "Brak dostępu do tej klasy");
    }

    private string GenerateJoinCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Range(0, 8).Select(_ => chars[random.Next(chars.Length)]).ToArray());
    }
}

