using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Entities;
using ProjektZTPAI2.Exceptions;

namespace ProjektZTPAI2.Services;

public class AuthService : IAuthService
{
    private readonly IMemoRiseDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(IMemoRiseDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new BadRequestException("PASSWORD_MISMATCH", "Hasła nie są identyczne");

        ValidatePassword(request.Password);
        ValidateName(request.FirstName, "Imię");
        ValidateName(request.LastName, "Nazwisko");

        var role = request.Role;
        if (role != "student" && role != "teacher")
            role = "student";

        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (existingUser != null)
            throw new ConflictException("EMAIL_EXISTS", "Podany adres email jest już zajęty");

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
            Role = role,
            Enabled = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new LoginResponse(user.Id, user.Email, user.FirstName, user.LastName, user.Role, token);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            throw new UnauthorizedException("INVALID_CREDENTIALS", "Nieprawidłowy email lub hasło");

        if (!user.Enabled)
            throw new ForbiddenException("ACCOUNT_DISABLED", "Konto zostało zablokowane");

        var token = GenerateJwtToken(user);

        return new LoginResponse(user.Id, user.Email, user.FirstName, user.LastName, user.Role, token);
    }

    public async Task<UserProfileResponse> GetCurrentUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId)
                   ?? throw new NotFoundException("USER_NOT_FOUND", "Użytkownik nie istnieje");

        return new UserProfileResponse(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.Bio, user.Enabled);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _context.Users.FindAsync(userId)
                   ?? throw new NotFoundException("USER_NOT_FOUND", "Użytkownik nie istnieje");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.Password))
            throw new BadRequestException("INVALID_PASSWORD", "Aktualne hasło jest nieprawidłowe");

        ValidatePassword(request.NewPassword);

        user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
        var user = await _context.Users.FindAsync(userId)
                   ?? throw new NotFoundException("USER_NOT_FOUND", "Użytkownik nie istnieje");

        ValidateName(request.FirstName, "Imię");
        ValidateName(request.LastName, "Nazwisko");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Bio = request.Bio;
        await _context.SaveChangesAsync();
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));

        var claims = new[]
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("email", user.Email),
            new Claim("role", user.Role),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "1440")),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static void ValidatePassword(string password)
    {
        var errors = new List<string>();
        if (password.Length < 8) errors.Add("Hasło musi mieć minimum 8 znaków");
        if (password.Length > 72) errors.Add("Hasło może mieć maksimum 72 znaków");
        if (!Regex.IsMatch(password, @"\p{Lu}")) errors.Add("Hasło musi zawierać wielką literę");
        if (!Regex.IsMatch(password, @"\p{Ll}")) errors.Add("Hasło musi zawierać małą literę");
        if (!Regex.IsMatch(password, @"[0-9]")) errors.Add("Hasło musi zawierać cyfrę");

        if (errors.Count > 0)
            throw new BadRequestException("INVALID_PASSWORD", string.Join(". ", errors));
    }

    private static void ValidateName(string name, string fieldName)
    {
        if (name.Length < 2 || name.Length > 100 || !Regex.IsMatch(name, @"^[\p{L}\s\-]+$"))
            throw new BadRequestException($"INVALID_{fieldName.ToUpper()}", $"{fieldName} musi mieć od 2 do 100 znaków i zawierać tylko litery");
    }
}

