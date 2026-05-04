using ProjektZTPAI2.DTOs;

namespace ProjektZTPAI2.Services;

public interface IStudyService
{
    Task<NextCardResponse> GetNextCardAsync(int userId, int deckId);
    Task<object> RecordAnswerAsync(int userId, AnswerRequest request);
    Task<ProgressStatsResponse> GetStatsAsync(int userId);
    Task<DeckProgressDetailResponse> GetDeckProgressAsync(int userId, int deckId);
    Task ResetProgressAsync(int userId, int deckId);
}

