using ProjektZTPAI2.DTOs;

namespace ProjektZTPAI2.Services;

public interface IDeckService
{
    Task<List<DeckResponse>> GetTeacherDecksAsync(int teacherId);
    Task<DeckDetailResponse> GetDeckByIdAsync(int deckId, int userId, string role);
    Task<DeckDetailResponse> CreateDeckAsync(int teacherId, CreateDeckRequest request);
    Task<DeckDetailResponse> UpdateDeckAsync(int deckId, int userId, string role, UpdateDeckRequest request);
    Task DeleteDeckAsync(int deckId, int userId, string role);
    Task<List<CardResponse>> GetCardsAsync(int deckId, int userId, string role);
    Task<CardResponse> CreateCardAsync(int deckId, int userId, string role, CreateCardRequest request);
    Task<CardResponse> UpdateCardAsync(int deckId, int cardId, int userId, string role, UpdateCardRequest request);
    Task DeleteCardAsync(int deckId, int cardId, int userId, string role);
    Task<List<DeckResponse>> GetClassDecksAsync(int classId, int userId, string role);
    Task AssignDeckToClassAsync(int classId, int deckId, int userId, string role);
    Task AssignMultipleDecksToClassAsync(int classId, int[] deckIds, int userId, string role);
    Task UnassignDeckFromClassAsync(int classId, int deckId, int userId, string role);
}

