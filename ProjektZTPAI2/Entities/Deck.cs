using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("decks")]
public class Deck
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("teacher_id")]
    public int TeacherId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [MaxLength(20)]
    [Column("level")]
    public string Level { get; set; } = "beginner";

    [MaxLength(500)]
    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("TeacherId")]
    public User Teacher { get; set; } = null!;

    public ICollection<Card> Cards { get; set; } = new List<Card>();
    public ICollection<ClassDeck> ClassDecks { get; set; } = new List<ClassDeck>();
}

