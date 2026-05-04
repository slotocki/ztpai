using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("cards")]
public class Card
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("deck_id")]
    public int DeckId { get; set; }

    [Required]
    [Column("front")]
    public string Front { get; set; } = string.Empty;

    [Required]
    [Column("back")]
    public string Back { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("image_path")]
    public string? ImagePath { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("DeckId")]
    public Deck Deck { get; set; } = null!;

    public ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}

