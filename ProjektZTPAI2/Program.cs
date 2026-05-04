using System.Text;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjektZTPAI2.Consumers;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.Hubs;
using ProjektZTPAI2.Middleware;
using ProjektZTPAI2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IMemoRiseDbContext, MemoRiseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .ConfigureWarnings(w => w.Ignore(
               Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDeckService, DeckService>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IStudyService, StudyService>();
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StudyCompletedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var messageBus = builder.Configuration.GetSection("MessageBus");
        var host = messageBus["Host"] ?? "localhost";
        var port = messageBus.GetValue<int>("Port", 5672);
        var username = messageBus["Username"] ?? "guest";
        var password = messageBus["Password"] ?? "guest";

        cfg.Host(host, (ushort)port, "/", h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.ReceiveEndpoint("study-completed", e =>
        {
            e.ConfigureConsumer<StudyCompletedConsumer>(context);
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MemoRise API",
        Version = "v1",
        Description = "API do platformy nauki fiszek MemoRise"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Wpisz token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MemoRise API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<ClassProgressHub>("/hubs/class-progress");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MemoRiseDbContext>();
    db.Database.Migrate();
    await SeedDatabase(db);
}

app.Run();

static async System.Threading.Tasks.Task SeedDatabase(MemoRiseDbContext db)
{
    if (db.Users.Any()) return; // już zasilono

    var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123", workFactor: 12);
    var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    var student = new ProjektZTPAI2.Entities.User
    {
        FirstName = "Jan", LastName = "Kowalski",
        Email = "jan.kowalski@example.com", Role = "student",
        Bio = "Lubi programować w JS i PL/SQL.", Enabled = true,
        Password = passwordHash, CreatedAt = now
    };
    var teacher = new ProjektZTPAI2.Entities.User
    {
        FirstName = "Anna", LastName = "Nowak",
        Email = "anna.nowak@example.com", Role = "teacher",
        Bio = "Nauczycielka języka niemieckiego.", Enabled = true,
        Password = passwordHash, CreatedAt = now
    };
    var admin = new ProjektZTPAI2.Entities.User
    {
        FirstName = "Admin", LastName = "System",
        Email = "admin@memorise.pl", Role = "admin",
        Bio = "Administrator systemu.", Enabled = true,
        Password = passwordHash, CreatedAt = now
    };
    db.Users.AddRange(student, teacher, admin);
    await db.SaveChangesAsync();

    var schoolClass = new ProjektZTPAI2.Entities.SchoolClass
    {
        TeacherId = teacher.Id, Name = "Klasa 4a - niemiecki",
        Description = "Kurs języka niemieckiego dla klasy 4a",
        JoinCode = "ABC12345", Language = "de", CreatedAt = now
    };
    db.Classes.Add(schoolClass);
    await db.SaveChangesAsync();

    db.ClassMembers.Add(new ProjektZTPAI2.Entities.ClassMember
    {
        ClassId = schoolClass.Id, StudentId = student.Id, JoinedAt = now
    });

    var deck = new ProjektZTPAI2.Entities.Deck
    {
        TeacherId = teacher.Id, Title = "Die Tiere",
        Description = "Słownictwo - zwierzęta", Level = "beginner", CreatedAt = now
    };
    db.Decks.Add(deck);
    await db.SaveChangesAsync();

    db.ClassDecks.Add(new ProjektZTPAI2.Entities.ClassDeck
    {
        ClassId = schoolClass.Id, DeckId = deck.Id, AssignedAt = now
    });

    db.Cards.AddRange(
        new ProjektZTPAI2.Entities.Card { DeckId = deck.Id, Front = "der Hund", Back = "pies", CreatedAt = now },
        new ProjektZTPAI2.Entities.Card { DeckId = deck.Id, Front = "die Katze", Back = "kot", CreatedAt = now },
        new ProjektZTPAI2.Entities.Card { DeckId = deck.Id, Front = "der Vogel", Back = "ptak", CreatedAt = now },
        new ProjektZTPAI2.Entities.Card { DeckId = deck.Id, Front = "das Pferd", Back = "koń", CreatedAt = now },
        new ProjektZTPAI2.Entities.Card { DeckId = deck.Id, Front = "die Kuh", Back = "krowa", CreatedAt = now }
    );

    db.Tasks.Add(new ProjektZTPAI2.Entities.TaskEntity
    {
        ClassId = schoolClass.Id, DeckId = deck.Id,
        Title = "Nauka słówek - die Tiere",
        Description = "Proszę nauczyć się słówek ze zwierzętami do poniedziałku",
        DueDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
        CreatedAt = now
    });

    await db.SaveChangesAsync();
}

public partial class Program { }

