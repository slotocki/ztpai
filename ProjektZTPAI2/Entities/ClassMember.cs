using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("class_members")]
public class ClassMember
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("class_id")]
    public int ClassId { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("joined_at")]
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("ClassId")]
    public SchoolClass SchoolClass { get; set; } = null!;

    [ForeignKey("StudentId")]
    public User Student { get; set; } = null!;
}

