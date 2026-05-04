using Microsoft.EntityFrameworkCore;
using ProjektZTPAI2.Data;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Entities;
using ProjektZTPAI2.Exceptions;

namespace ProjektZTPAI2.Services;

public class DeckService : IDeckService
{
    private readonly IMemoRiseDbContext _context;

    public DeckService(IMemoRiseDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeckResponse>> GetTeacherDecksAsync(int teacherId)
    {
        return await _context.Decks
            .Where(d => d.TeacherId == teacherId)
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DeckResponse(d.Id, d.TeacherId, d.Title, d.Description, d.Level, d.ImageUrl, d.CreatedAt))
            .ToListAsync();
    }

    public async Task<DeckDetailResponse> GetDeckByIdAsync(int deckId, int userId, string role)
    {
        var deck = await _context.Decks
            .Include(d => d.ClassDecks)
            .ThenInclude(cd => cd.SchoolClass)
            .FirstOrDefaultAsync(d => d.Id == deckId)
            ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        await EnsureDeckAccess(deck, userId, role);

        return MapToDeckDetail(deck);
    }

    public async Task<DeckDetailResponse> CreateDeckAsync(int teacherId, CreateDeckRequest request)
    {
        var level = ValidateLevel(request.Level);

        var deck = new Deck
        {
            TeacherId = teacherId,
            Title = request.Title,
            Description = request.Description,
            Level = level,
            ImageUrl = request.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        _context.Decks.Add(deck);
        await _context.SaveChangesAsync();

        if (request.ClassIds is { Length: > 0 })
        {
            foreach (var classId in request.ClassIds)
            {
                var schoolClass = await _context.Classes.FindAsync(classId);
                if (schoolClass != null && schoolClass.TeacherId == teacherId)
                {
                    _context.ClassDecks.Add(new ClassDeck
                    {
                        ClassId = classId,
                        DeckId = deck.Id,
                        AssignedAt = DateTime.UtcNow
                    });
                }
            }
            await _context.SaveChangesAsync();
        }

        var result = await _context.Decks
            .Include(d => d.ClassDecks)
            .ThenInclude(cd => cd.SchoolClass)
            .FirstAsync(d => d.Id == deck.Id);

        return MapToDeckDetail(result);
    }

    public async Task<DeckDetailResponse> UpdateDeckAsync(int deckId, int userId, string role, UpdateDeckRequest request)
    {
        var deck = await _context.Decks
            .Include(d => d.ClassDecks)
            .ThenInclude(cd => cd.SchoolClass)
            .FirstOrDefaultAsync(d => d.Id == deckId)
            ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do edycji zestawu");

        deck.Title = request.Title;
        deck.Description = request.Description;
        deck.Level = ValidateLevel(request.Level);
        deck.ImageUrl = request.ImageUrl;

        await _context.SaveChangesAsync();

        return MapToDeckDetail(deck);
    }

    public async Task DeleteDeckAsync(int deckId, int userId, string role)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do usunięcia zestawu");

        _context.Decks.Remove(deck);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CardResponse>> GetCardsAsync(int deckId, int userId, string role)
    {
        var deck = await _context.Decks
            .Include(d => d.ClassDecks)
            .FirstOrDefaultAsync(d => d.Id == deckId)
            ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        await EnsureDeckAccess(deck, userId, role);

        return await _context.Cards
            .Where(c => c.DeckId == deckId)
            .OrderBy(c => c.Id)
            .Select(c => new CardResponse(c.Id, c.DeckId, c.Front, c.Back, c.ImagePath, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<CardResponse> CreateCardAsync(int deckId, int userId, string role, CreateCardRequest request)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do tworzenia fiszek");

        var card = new Card
        {
            DeckId = deckId,
            Front = request.Front,
            Back = request.Back,
            ImagePath = request.ImagePath,
            CreatedAt = DateTime.UtcNow
        };

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        return new CardResponse(card.Id, card.DeckId, card.Front, card.Back, card.ImagePath, card.CreatedAt);
    }

    public async Task<CardResponse> UpdateCardAsync(int deckId, int cardId, int userId, string role, UpdateCardRequest request)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do edycji fiszek");

        var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId && c.DeckId == deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Fiszka nie istnieje");

        card.Front = request.Front;
        card.Back = request.Back;
        card.ImagePath = request.ImagePath;

        await _context.SaveChangesAsync();

        return new CardResponse(card.Id, card.DeckId, card.Front, card.Back, card.ImagePath, card.CreatedAt);
    }

    public async Task DeleteCardAsync(int deckId, int cardId, int userId, string role)
    {
        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień do usuwania fiszek");

        var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId && c.DeckId == deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Fiszka nie istnieje");

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DeckResponse>> GetClassDecksAsync(int classId, int userId, string role)
    {
        await EnsureClassAccess(classId, userId, role);

        return await _context.ClassDecks
            .Where(cd => cd.ClassId == classId)
            .Include(cd => cd.Deck)
            .Select(cd => new DeckResponse(cd.Deck.Id, cd.Deck.TeacherId, cd.Deck.Title, cd.Deck.Description, cd.Deck.Level, cd.Deck.ImageUrl, cd.Deck.CreatedAt))
            .ToListAsync();
    }

    public async Task AssignDeckToClassAsync(int classId, int deckId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień");

        var deck = await _context.Decks.FindAsync(deckId)
                   ?? throw new NotFoundException("NOT_FOUND", "Zestaw nie istnieje");

        if (role != "admin" && deck.TeacherId != userId)
            throw new ForbiddenException("FORBIDDEN", "To nie jest Twój zestaw");

        var exists = await _context.ClassDecks.AnyAsync(cd => cd.ClassId == classId && cd.DeckId == deckId);
        if (!exists)
        {
            _context.ClassDecks.Add(new ClassDeck { ClassId = classId, DeckId = deckId, AssignedAt = DateTime.UtcNow });
            await _context.SaveChangesAsync();
        }
    }

    public async Task AssignMultipleDecksToClassAsync(int classId, int[] deckIds, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień");

        foreach (var deckId in deckIds)
        {
            var deck = await _context.Decks.FindAsync(deckId)
                       ?? throw new NotFoundException("NOT_FOUND", $"Zestaw o ID {deckId} nie istnieje");
            if (role != "admin" && deck.TeacherId != userId)
                throw new ForbiddenException("FORBIDDEN", $"Zestaw o ID {deckId} nie należy do Ciebie");
        }

        var oldAssignments = await _context.ClassDecks.Where(cd => cd.ClassId == classId).ToListAsync();
        _context.ClassDecks.RemoveRange(oldAssignments);

        foreach (var deckId in deckIds)
        {
            _context.ClassDecks.Add(new ClassDeck { ClassId = classId, DeckId = deckId, AssignedAt = DateTime.UtcNow });
        }

        await _context.SaveChangesAsync();
    }

    public async Task UnassignDeckFromClassAsync(int classId, int deckId, int userId, string role)
    {
        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role != "admin" && !(role == "teacher" && schoolClass.TeacherId == userId))
            throw new ForbiddenException("FORBIDDEN", "Brak uprawnień");

        var assignment = await _context.ClassDecks
            .FirstOrDefaultAsync(cd => cd.ClassId == classId && cd.DeckId == deckId);

        if (assignment != null)
        {
            _context.ClassDecks.Remove(assignment);
            await _context.SaveChangesAsync();
        }
    }

    private async Task EnsureDeckAccess(Deck deck, int userId, string role)
    {
        if (role == "admin" || deck.TeacherId == userId) return;

        var hasAccess = await _context.ClassDecks
            .Where(cd => cd.DeckId == deck.Id)
            .Join(_context.ClassMembers, cd => cd.ClassId, cm => cm.ClassId, (cd, cm) => cm)
            .AnyAsync(cm => cm.StudentId == userId);

        if (!hasAccess)
            throw new ForbiddenException("FORBIDDEN", "Brak dostępu do tego zestawu");
    }

    private async Task EnsureClassAccess(int classId, int userId, string role)
    {
        if (role == "admin") return;

        var schoolClass = await _context.Classes.FindAsync(classId)
                          ?? throw new NotFoundException("NOT_FOUND", "Klasa nie istnieje");

        if (role == "teacher" && schoolClass.TeacherId == userId) return;

        var isMember = await _context.ClassMembers.AnyAsync(cm => cm.ClassId == classId && cm.StudentId == userId);
        if (!isMember)
            throw new ForbiddenException("FORBIDDEN", "Brak dostępu do tej klasy");
    }

    private static string ValidateLevel(string level)
    {
        return level is "beginner" or "intermediate" or "advanced" ? level : "beginner";
    }

    private static DeckDetailResponse MapToDeckDetail(Deck deck)
    {
        var assignedClasses = deck.ClassDecks
            .Select(cd => new AssignedClassInfo(cd.SchoolClass.Id, cd.SchoolClass.Name))
            .ToList();

        return new DeckDetailResponse(deck.Id, deck.TeacherId, deck.Title, deck.Description, deck.Level, deck.ImageUrl, deck.CreatedAt, assignedClasses);
    }
}

