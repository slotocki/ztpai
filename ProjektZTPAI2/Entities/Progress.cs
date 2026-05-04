using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjektZTPAI2.Entities;

[Table("progress")]
public class Progress
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("card_id")]
    public int CardId { get; set; }

    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "new";

    [Column("correct_streak")]
    public int CorrectStreak { get; set; } = 0;

    [Column("wrong_streak")]
    public int WrongStreak { get; set; } = 0;

    [Column("last_reviewed")]
    public DateTime? LastReviewed { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [ForeignKey("CardId")]
    public Card Card { get; set; } = null!;
}

