using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Entities;

namespace ProjektZTPAI2.Data;

public interface IMemoRiseDbContext
{
    DbSet<User> Users { get; }
    DbSet<SchoolClass> Classes { get; }
    DbSet<ClassMember> ClassMembers { get; }
    DbSet<Deck> Decks { get; }
    DbSet<ClassDeck> ClassDecks { get; }
    DbSet<Card> Cards { get; }
    DbSet<Progress> Progresses { get; }
    DbSet<TaskEntity> Tasks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
