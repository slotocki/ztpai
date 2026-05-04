using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Contracts;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Entities;
using ProjektZTPAI2.Exceptions;

namespace ProjektZTPAI2.Services;

public class StudyService : IStudyService
{
    private readonly IMemoRiseDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public StudyService(IMemoRiseDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<NextCardResponse> GetNextCardAsync(int userId, int deckId)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        await EnsureDeckStudyAccess(deck, userId);

        var card = await _context.Cards
            .Where(c => c.DeckId == deckId)
            .GroupJoin(
                _context.Progresses.Where(p => p.UserId == userId),
                c => c.Id,
                p => p.CardId,
                (c, progresses) => new { Card = c, Progress = progresses.FirstOrDefault() }
            )
            .Where(x => x.Progress == null || x.Progress.Status == "new" || x.Progress.Status == "learning")
            .OrderBy(x => x.Progress == null ? 0 : x.Progress.Status == "new" ? 0 : 1)
            .ThenBy(x => x.Progress != null ? x.Progress.LastReviewed : (DateTime?)null)
            .Select(x => new { x.Card, x.Progress })
            .FirstOrDefaultAsync();

        if (card == null)
        {
            return new NextCardResponse(null, null, deck.Title, "Brak kart do nauki w tym zestawie");
        }

        var progress = card.Progress;
        if (progress == null)
        {
            progress = new Progress
            {
                UserId = userId,
                CardId = card.Card.Id,
                Status = "new",
                CorrectStreak = 0,
                WrongStreak = 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.Progresses.Add(progress);
            await _context.SaveChangesAsync();
        }

        return new NextCardResponse(
            new CardStudyInfo(card.Card.Id, card.Card.Front, card.Card.Back, card.Card.ImagePath),
            new ProgressInfo(progress.Status, progress.CorrectStreak, progress.WrongStreak),
            deck.Title,
            null
        );
    }

    public async Task<object> RecordAnswerAsync(int userId, AnswerRequest request)
    {
        var card = await _context.Cards
            .Include(c => c.Deck)
            .FirstOrDefaultAsync(c => c.Id == request.CardId)
            ?? throw new NotFoundException("NOT_FOUND", "Fiszka nie istnieje");

        await EnsureDeckStudyAccess(card.Deck, userId);

        var correct = request.Answer == "know";

        var progress = await _context.Progresses
            .FirstOrDefaultAsync(p => p.UserId == userId && p.CardId == request.CardId);

        if (progress == null)
        {
            progress = new Progress
            {
                UserId = userId,
                CardId = request.CardId,
                Status = "new",
                CorrectStreak = 0,
                WrongStreak = 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.Progresses.Add(progress);
        }

        if (correct)
        {
            progress.CorrectStreak += 1;
            progress.WrongStreak = 0;
            progress.Status = progress.CorrectStreak >= 2 ? "known" : "learning";
        }
        else
        {
            progress.CorrectStreak = 0;
            progress.WrongStreak += 1;
            progress.Status = "learning";
        }

        progress.LastReviewed = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var classDecks = await _context.ClassDecks
            .Where(cd => cd.DeckId == card.Deck.Id)
            .Select(cd => cd.ClassId)
            .ToListAsync();

        var totalCards = await _context.Cards.CountAsync(c => c.DeckId == card.Deck.Id);
        var knownCards = await _context.Cards
            .CountAsync(c => c.DeckId == card.Deck.Id && c.Progresses.Any(p => p.UserId == userId && p.Status == "known"));
        var score = totalCards > 0 ? (double)knownCards / totalCards * 100.0 : 0.0;

        foreach (var classId in classDecks)
        {
            await _publishEndpoint.Publish(new StudyCompletedEvent(
                userId,
                classId,
                card.Deck.Id,
                request.CardId,
                correct,
                progress.Status,
                progress.CorrectStreak,
                progress.WrongStreak,
                score,
                DateTime.UtcNow
            ));
        }

        return new
        {
            message = correct ? "Świetnie! Odpowiedź zapisana." : "Nie szkodzi, spróbuj ponownie!",
            progress = new ProgressInfo(progress.Status, progress.CorrectStreak, progress.WrongStreak)
        };
    }

    public async Task<ProgressStatsResponse> GetStatsAsync(int userId)
    {
        var stats = await _context.Progresses
            .Where(p => p.UserId == userId)
            .GroupBy(p => 1)
            .Select(g => new
            {
                TotalStudied = g.Select(p => p.CardId).Distinct().Count(),
                TotalKnown = g.Count(p => p.Status == "known"),
                TotalLearning = g.Count(p => p.Status == "learning")
            })
            .FirstOrDefaultAsync();

        var overall = stats != null
            ? new OverallStats(stats.TotalStudied, stats.TotalKnown, stats.TotalLearning)
            : new OverallStats(0, 0, 0);

        var deckProgress = await _context.Decks
            .Join(_context.ClassDecks, d => d.Id, cd => cd.DeckId, (d, cd) => new { Deck = d, cd.ClassId })
            .Join(_context.ClassMembers.Where(cm => cm.StudentId == userId), x => x.ClassId, cm => cm.ClassId, (x, cm) => x.Deck)
            .Distinct()
            .Select(d => new
            {
                d.Id,
                d.Title,
                ClassName = _context.ClassDecks
                    .Where(cd => cd.DeckId == d.Id)
                    .Join(_context.Classes, cd => cd.ClassId, c => c.Id, (cd, c) => c.Name)
                    .FirstOrDefault() ?? "Brak klasy",
                TotalCards = d.Cards.Count,
                KnownCards = d.Cards.Count(c => c.Progresses.Any(p => p.UserId == userId && p.Status == "known")),
                LearningCards = d.Cards.Count(c => c.Progresses.Any(p => p.UserId == userId && p.Status == "learning"))
            })
            .ToListAsync();

        var byDeck = deckProgress.Select(dp => new DeckProgressInfo(
            dp.Id, dp.Title, dp.ClassName, dp.TotalCards, dp.KnownCards, dp.LearningCards,
            dp.TotalCards > 0 ? Math.Round((double)dp.KnownCards / dp.TotalCards * 100, 1) : 0
        )).ToList();

        return new ProgressStatsResponse(overall, byDeck);
    }

    public async Task<DeckProgressDetailResponse> GetDeckProgressAsync(int userId, int deckId)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        await EnsureDeckStudyAccess(deck, userId);

        var stats = await _context.Cards
            .Where(c => c.DeckId == deckId)
            .GroupJoin(
                _context.Progresses.Where(p => p.UserId == userId),
                c => c.Id,
                p => p.CardId,
                (c, progresses) => progresses.FirstOrDefault()
            )
            .GroupBy(p => 1)
            .Select(g => new
            {
                TotalCards = g.Count(),
                KnownCards = g.Count(p => p != null && p.Status == "known"),
                LearningCards = g.Count(p => p != null && p.Status == "learning"),
                NewCards = g.Count(p => p == null || p.Status == "new")
            })
            .FirstOrDefaultAsync();

        var totalCards = stats?.TotalCards ?? 0;
        var knownCards = stats?.KnownCards ?? 0;
        var learningCards = stats?.LearningCards ?? 0;
        var newCards = stats?.NewCards ?? 0;

        return new DeckProgressDetailResponse(
            deckId, deck.Title, totalCards, knownCards, learningCards, newCards,
            totalCards > 0 ? Math.Round((double)knownCards / totalCards * 100, 1) : 0
        );
    }

    public async Task ResetProgressAsync(int userId, int deckId)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        await EnsureDeckStudyAccess(deck, userId);

        var cardIds = await _context.Cards
            .Where(c => c.DeckId == deckId)
            .Select(c => c.Id)
            .ToListAsync();

        var progresses = await _context.Progresses
            .Where(p => p.UserId == userId && cardIds.Contains(p.CardId))
            .ToListAsync();

        _context.Progresses.RemoveRange(progresses);
        await _context.SaveChangesAsync();
    }

    private async Task EnsureDeckStudyAccess(Deck deck, int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user?.Role == "admin" || deck.TeacherId == userId) return;

        var hasAccess = await _context.ClassDecks
            .Where(cd => cd.DeckId == deck.Id)
            .Join(_context.ClassMembers, cd => cd.ClassId, cm => cm.ClassId, (cd, cm) => cm)
            .AnyAsync(cm => cm.StudentId == userId);

        if (!hasAccess)
            throw new ForbiddenException("FORBIDDEN", "Brak dostępu do tego zestawu");
    }
}
