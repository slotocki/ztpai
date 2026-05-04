using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("firstname")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("lastname")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("password")]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("role")]
    public string Role { get; set; } = "student";

    [Column("bio")]
    public string? Bio { get; set; }

    [Column("enabled")]
    public bool Enabled { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SchoolClass> TeacherClasses { get; set; } = new List<SchoolClass>();
    public ICollection<ClassMember> ClassMemberships { get; set; } = new List<ClassMember>();
    public ICollection<Deck> TeacherDecks { get; set; } = new List<Deck>();
    public ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}

