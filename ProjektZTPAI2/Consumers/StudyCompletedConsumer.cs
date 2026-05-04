using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Contracts;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.Hubs;

namespace ProjektZTPAI2.Consumers;

public class StudyCompletedConsumer : IConsumer<StudyCompletedEvent>
{
    private readonly IMemoRiseDbContext _context;
    private readonly IHubContext<ClassProgressHub> _hubContext;

    public StudyCompletedConsumer(IMemoRiseDbContext context, IHubContext<ClassProgressHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task Consume(ConsumeContext<StudyCompletedEvent> context)
    {
        var message = context.Message;

        var progresses = await _context.Progresses
            .Join(_context.Cards.Where(c => c.DeckId == message.DeckId),
                  p => p.CardId,
                  c => c.Id,
                  (p, c) => p)
            .Where(p => p.UserId == message.UserId)
            .ToListAsync();

        foreach (var progress in progresses)
        {
            progress.LastReviewed = message.CompletionTime;
        }

        await _context.SaveChangesAsync();

        var student = await _context.Users.FindAsync(message.UserId);
        var deck = await _context.Decks.FindAsync(message.DeckId);

        await _hubContext.Clients.Group($"class-{message.ClassId}")
            .SendAsync("StudentProgressUpdated", new
            {
                studentId = message.UserId,
                studentName = student != null ? $"{student.FirstName} {student.LastName}" : null,
                deckId = message.DeckId,
                deckTitle = deck?.Title,
                correct = message.Correct,
                status = message.Status,
                correctStreak = message.CorrectStreak,
                wrongStreak = message.WrongStreak,
                timestamp = message.CompletionTime
            });
    }
}
