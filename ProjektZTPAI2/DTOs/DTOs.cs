using System.ComponentModel.DataAnnotations;

namespace ProjektZTPAI2.DTOs;

public record RegisterRequest(
    [Required][EmailAddress][MaxLength(150)] string Email,
    [Required][MinLength(8)][MaxLength(72)] string Password,
    [Required] string ConfirmPassword,
    [Required][MinLength(2)][MaxLength(100)] string FirstName,
    [Required][MinLength(2)][MaxLength(100)] string LastName,
    string Role = "student"
);

public record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record LoginResponse(int Id, string Email, string FirstName, string LastName, string Role, string Token);

public record UserProfileResponse(int Id, string Email, string FirstName, string LastName, string Role, string? Bio, bool Enabled);

public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required][MinLength(8)][MaxLength(72)] string NewPassword
);

public record UpdateProfileRequest(
    [Required][MinLength(2)][MaxLength(100)] string FirstName,
    [Required][MinLength(2)][MaxLength(100)] string LastName,
    string? Bio
);

public record CreateClassRequest(
    [Required][MaxLength(200)] string Name,
    string? Description,
    [MaxLength(50)] string? Language
);

public record ClassResponse(int Id, int TeacherId, string? TeacherName, string Name, string? Description, string JoinCode, string? Language, DateTime CreatedAt);

public record JoinClassRequest([Required][StringLength(8, MinimumLength = 8)] string JoinCode);

public record ClassMemberResponse(int Id, int StudentId, string FirstName, string LastName, string Email, DateTime JoinedAt);

public record CreateDeckRequest(
    [Required][MaxLength(200)] string Title,
    string? Description,
    string Level = "beginner",
    string? ImageUrl = null,
    int[]? ClassIds = null
);

public record UpdateDeckRequest(
    [Required][MaxLength(200)] string Title,
    string? Description,
    string Level = "beginner",
    string? ImageUrl = null
);

public record DeckResponse(int Id, int TeacherId, string Title, string? Description, string Level, string? ImageUrl, DateTime CreatedAt);

public record DeckDetailResponse(int Id, int TeacherId, string Title, string? Description, string Level, string? ImageUrl, DateTime CreatedAt, List<AssignedClassInfo> AssignedClasses);

public record AssignedClassInfo(int Id, string Name);

public record CreateCardRequest(
    [Required] string Front,
    [Required] string Back,
    string? ImagePath = null
);

public record UpdateCardRequest(
    [Required] string Front,
    [Required] string Back,
    string? ImagePath = null
);

public record CardResponse(int Id, int DeckId, string Front, string Back, string? ImagePath, DateTime CreatedAt);

public record AnswerRequest(
    [Required] int CardId,
    [Required][RegularExpression("know|dont_know")] string Answer
);

public record NextCardResponse(CardStudyInfo? Card, ProgressInfo? Progress, string? DeckTitle, string? Message);

public record CardStudyInfo(int Id, string Front, string Back, string? ImagePath);

public record ProgressInfo(string Status, int CorrectStreak, int WrongStreak);

public record ProgressStatsResponse(OverallStats Overall, List<DeckProgressInfo> ByDeck);

public record OverallStats(int TotalStudied, int TotalKnown, int TotalLearning);

public record DeckProgressInfo(int DeckId, string DeckTitle, string? ClassName, int TotalCards, int KnownCards, int LearningCards, double Progress);

public record DeckProgressDetailResponse(int DeckId, string DeckTitle, int TotalCards, int KnownCards, int LearningCards, int NewCards, double Progress);

public record CreateTaskRequest(
    [Required][MaxLength(200)] string Title,
    string? Description,
    int? DeckId,
    DateTime? DueDate
);

public record TaskResponse(int Id, int ClassId, int? DeckId, string? DeckTitle, string Title, string? Description, DateTime? DueDate, DateTime CreatedAt);

public record UpdateRoleRequest([Required][RegularExpression("student|teacher|admin")] string Role);

public record UpdateStatusRequest([Required] bool Enabled);

public record AdminUserResponse(int Id, string FirstName, string LastName, string Email, string Role, bool Enabled, string? Bio);

public record AdminClassResponse(int Id, string Name, string? Description, int TeacherId, string? TeacherName, string JoinCode, string? Language, DateTime CreatedAt);

public record StudentProgressResponse(int StudentId, string StudentName, string Email, List<StudentDeckProgress> Decks);

public record StudentDeckProgress(int DeckId, string DeckTitle, int TotalCards, int KnownCards, int LearningCards, double Progress);


public record ApiResponse<T>(bool Ok, T? Data, ApiError? Error);

public record ApiError(string Code, string Message);

