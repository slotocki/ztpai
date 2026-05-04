using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("classes")]
public class SchoolClass
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("teacher_id")]
    public int TeacherId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Required]
    [MaxLength(8)]
    [Column("join_code")]
    public string JoinCode { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("language")]
    public string? Language { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("TeacherId")]
    public User Teacher { get; set; } = null!;

    public ICollection<ClassMember> Members { get; set; } = new List<ClassMember>();
    public ICollection<ClassDeck> ClassDecks { get; set; } = new List<ClassDeck>();
    public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
}


