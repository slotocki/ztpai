namespace ProjektZTPAI2.Contracts;

public record StudyCompletedEvent(
    int UserId,
    int ClassId,
    int DeckId,
    int CardId,
    bool Correct,
    string Status,
    int CorrectStreak,
    int WrongStreak,
    double Score,
    DateTime CompletionTime
);
