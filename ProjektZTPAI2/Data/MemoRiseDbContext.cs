using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Entities;

namespace ProjektZTPAI2.Data;

public class MemoRiseDbContext : DbContext, IMemoRiseDbContext
{
    public MemoRiseDbContext(DbContextOptions<MemoRiseDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<ClassMember> ClassMembers => Set<ClassMember>();
    public DbSet<Deck> Decks => Set<Deck>();
    public DbSet<ClassDeck> ClassDecks => Set<ClassDeck>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Progress> Progresses => Set<Progress>();
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // SchoolClass
        modelBuilder.Entity<SchoolClass>(entity =>
        {
            entity.HasIndex(e => e.JoinCode).IsUnique();
            entity.HasOne(e => e.Teacher)
                .WithMany(u => u.TeacherClasses)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ClassMember
        modelBuilder.Entity<ClassMember>(entity =>
        {
            entity.HasIndex(e => new { e.ClassId, e.StudentId }).IsUnique();
            entity.HasOne(e => e.SchoolClass)
                .WithMany(c => c.Members)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Student)
                .WithMany(u => u.ClassMemberships)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Deck
        modelBuilder.Entity<Deck>(entity =>
        {
            entity.HasOne(e => e.Teacher)
                .WithMany(u => u.TeacherDecks)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ClassDeck
        modelBuilder.Entity<ClassDeck>(entity =>
        {
            entity.HasIndex(e => new { e.ClassId, e.DeckId }).IsUnique();
            entity.HasOne(e => e.SchoolClass)
                .WithMany(c => c.ClassDecks)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Deck)
                .WithMany(d => d.ClassDecks)
                .HasForeignKey(e => e.DeckId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Card
        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasOne(e => e.Deck)
                .WithMany(d => d.Cards)
                .HasForeignKey(e => e.DeckId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Progress
        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.CardId }).IsUnique();
            entity.HasOne(e => e.User)
                .WithMany(u => u.Progresses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Card)
                .WithMany(c => c.Progresses)
                .HasForeignKey(e => e.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // TaskEntity
        modelBuilder.Entity<TaskEntity>(entity =>
        {
            entity.HasOne(e => e.SchoolClass)
                .WithMany(c => c.Tasks)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Deck)
                .WithMany()
                .HasForeignKey(e => e.DeckId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Seed data — wykonywane imperatywnie w Program.cs po migracji
    }
}

