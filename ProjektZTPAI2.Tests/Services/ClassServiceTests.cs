using Moq;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Entities;
using ProjektZTPAI2.Exceptions;
using ProjektZTPAI2.Services;

namespace ProjektZTPAI2.Tests.Services;

public class ClassServiceTests
{
    private static Mock<IMemoRiseDbContext> CreateMockContext(
        List<User>? users = null,
        List<SchoolClass>? classes = null,
        List<ClassMember>? members = null)
    {
        var mockCtx = new Mock<IMemoRiseDbContext>();

        if (users != null)
        {
            var mockSet = users.AsQueryable().BuildMockDbSet();
            mockSet.Setup(x => x.FindAsync(It.IsAny<object?[]?>())).ReturnsAsync((object?[]? keys) => users.FirstOrDefault(u => u.Id == (int)(keys![0]!)));
            mockSet.Setup(x => x.FindAsync(It.IsAny<object?[]?>(), It.IsAny<CancellationToken>())).ReturnsAsync((object?[]? keys, CancellationToken _) => users.FirstOrDefault(u => u.Id == (int)(keys![0]!)));
            mockCtx.Setup(c => c.Users).Returns(mockSet.Object);
        }

        if (classes != null)
        {
            var mockSet = classes.AsQueryable().BuildMockDbSet();
            mockSet.Setup(x => x.FindAsync(It.IsAny<object?[]?>())).ReturnsAsync((object?[]? keys) => classes.FirstOrDefault(c => c.Id == (int)(keys![0]!)));
            mockSet.Setup(x => x.FindAsync(It.IsAny<object?[]?>(), It.IsAny<CancellationToken>())).ReturnsAsync((object?[]? keys, CancellationToken _) => classes.FirstOrDefault(c => c.Id == (int)(keys![0]!)));
            mockCtx.Setup(c => c.Classes).Returns(mockSet.Object);
        }

        if (members != null)
        {
            var mockSet = members.AsQueryable().BuildMockDbSet();
            mockCtx.Setup(c => c.ClassMembers).Returns(mockSet.Object);
        }

        mockCtx.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        return mockCtx;
    }

    [Fact]
    public async Task GetClassesAsync_ShouldReturnTeacherClasses_WhenRoleIsTeacher()
    {
        var teacher = new User { Id = 1, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var cls1 = new SchoolClass { Id = 1, TeacherId = 1, Teacher = teacher, Name = "Klasa 1", JoinCode = "AAA11111", CreatedAt = DateTime.UtcNow };
        var cls2 = new SchoolClass { Id = 2, TeacherId = 2, Name = "Klasa 2", JoinCode = "BBB22222", CreatedAt = DateTime.UtcNow };

        var mockCtx = CreateMockContext(users: [teacher], classes: [cls1, cls2]);
        var service = new ClassService(mockCtx.Object);

        var result = await service.GetClassesAsync(1, "teacher");

        Assert.Single(result);
        Assert.Equal("Klasa 1", result[0].Name);
    }

    [Fact]
    public async Task GetClassesAsync_ShouldReturnMemberClasses_WhenRoleIsStudent()
    {
        var student = new User { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com", Password = "hash", Role = "student", Enabled = true };
        var teacher = new User { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var cls = new SchoolClass { Id = 1, TeacherId = 2, Teacher = teacher, Name = "Klasa A", JoinCode = "AAA11111", CreatedAt = DateTime.UtcNow };
        var member = new ClassMember { Id = 1, ClassId = 1, StudentId = 1, Student = student, SchoolClass = cls, JoinedAt = DateTime.UtcNow };
        cls.Members.Add(member);

        var mockCtx = CreateMockContext(users: [student, teacher], classes: [cls], members: [member]);
        var service = new ClassService(mockCtx.Object);

        var result = await service.GetClassesAsync(1, "student");

        Assert.Single(result);
        Assert.Equal("Klasa A", result[0].Name);
    }

    [Fact]
    public async Task CreateClassAsync_ShouldGenerateJoinCode_AndReturnClass()
    {
        var teacher = new User { Id = 1, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var mockCtx = CreateMockContext(users: [teacher], classes: []);
        var service = new ClassService(mockCtx.Object);

        var request = new CreateClassRequest("Nowa klasa", "Opis", "de");
        var result = await service.CreateClassAsync(1, request);

        Assert.NotNull(result);
        Assert.Equal("Nowa klasa", result.Name);
        Assert.False(string.IsNullOrEmpty(result.JoinCode));
        Assert.Equal(8, result.JoinCode.Length);

        mockCtx.Verify(c => c.Classes.Add(It.Is<SchoolClass>(sc => sc.Name == "Nowa klasa")), Times.Once);
        mockCtx.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task JoinClassAsync_ShouldAddStudent_WhenCodeIsValid()
    {
        var student = new User { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com", Password = "hash", Role = "student", Enabled = true };
        var teacher = new User { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var cls = new SchoolClass { Id = 1, TeacherId = 2, Teacher = teacher, Name = "Klasa A", JoinCode = "ABC12345", Language = "de", CreatedAt = DateTime.UtcNow };

        var mockCtx = CreateMockContext(users: [student, teacher], classes: [cls], members: []);
        var service = new ClassService(mockCtx.Object);

        var result = await service.JoinClassAsync(1, new JoinClassRequest("ABC12345"));

        Assert.Equal("Klasa A", result.Name);
        mockCtx.Verify(c => c.ClassMembers.Add(It.Is<ClassMember>(cm => cm.ClassId == 1 && cm.StudentId == 1)), Times.Once);
        mockCtx.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task JoinClassAsync_ShouldThrow_WhenAlreadyMember()
    {
        var student = new User { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com", Password = "hash", Role = "student", Enabled = true };
        var teacher = new User { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var cls = new SchoolClass { Id = 1, TeacherId = 2, Teacher = teacher, Name = "Klasa A", JoinCode = "ABC12345", CreatedAt = DateTime.UtcNow };
        var member = new ClassMember { Id = 1, ClassId = 1, StudentId = 1, SchoolClass = cls, JoinedAt = DateTime.UtcNow };

        var mockCtx = CreateMockContext(users: [student, teacher], classes: [cls], members: [member]);
        var service = new ClassService(mockCtx.Object);

        await Assert.ThrowsAsync<ConflictException>(() => service.JoinClassAsync(1, new JoinClassRequest("ABC12345")));
    }

    [Fact]
    public async Task DeleteClassAsync_ShouldThrow_WhenUserIsNotOwner()
    {
        var cls = new SchoolClass { Id = 1, TeacherId = 2, Name = "Klasa A", JoinCode = "ABC12345", CreatedAt = DateTime.UtcNow };

        var mockCtx = CreateMockContext(classes: [cls]);
        var service = new ClassService(mockCtx.Object);

        await Assert.ThrowsAsync<ForbiddenException>(() => service.DeleteClassAsync(1, 1, "teacher"));
    }

    [Fact]
    public async Task GetMembersAsync_ShouldReturnMembers_WhenTeacherOwnsClass()
    {
        var student = new User { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com", Password = "hash", Role = "student", Enabled = true };
        var teacher = new User { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", Password = "hash", Role = "teacher", Enabled = true };
        var cls = new SchoolClass { Id = 1, TeacherId = 2, Teacher = teacher, Name = "Klasa A", JoinCode = "ABC12345", CreatedAt = DateTime.UtcNow };
        var member = new ClassMember { Id = 1, ClassId = 1, StudentId = 1, Student = student, SchoolClass = cls, JoinedAt = DateTime.UtcNow };

        var mockCtx = CreateMockContext(users: [student, teacher], classes: [cls], members: [member]);
        var service = new ClassService(mockCtx.Object);

        var result = await service.GetMembersAsync(1, 2, "teacher");

        Assert.Single(result);
        Assert.Equal("Jan", result[0].FirstName);
    }
}
