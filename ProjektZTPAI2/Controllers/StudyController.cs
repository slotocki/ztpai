using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Services;

namespace ProjektZTPAI2.Controllers;

[Authorize]
public class StudyController : BaseApiController
{
    private readonly IStudyService _studyService;

    public StudyController(IStudyService studyService)
    {
        _studyService = studyService;
    }

    [HttpGet("api/study/next")]
    public async Task<IActionResult> GetNextCard([FromQuery] int deckId)
    {
        var result = await _studyService.GetNextCardAsync(GetUserId(), deckId);
        return Ok(new ApiResponse<NextCardResponse>(true, result, null));
    }

    [HttpPost("api/progress/answer")]
    public async Task<IActionResult> Answer([FromBody] AnswerRequest request)
    {
        var result = await _studyService.RecordAnswerAsync(GetUserId(), request);
        return Ok(new ApiResponse<object>(true, result, null));
    }

    [HttpGet("api/progress/stats")]
    public async Task<IActionResult> Stats()
    {
        var result = await _studyService.GetStatsAsync(GetUserId());
        return Ok(new ApiResponse<ProgressStatsResponse>(true, result, null));
    }

    [HttpGet("api/progress/deck/{deckId:int}")]
    public async Task<IActionResult> DeckProgress(int deckId)
    {
        var result = await _studyService.GetDeckProgressAsync(GetUserId(), deckId);
        return Ok(new ApiResponse<DeckProgressDetailResponse>(true, result, null));
    }

    [HttpPost("api/progress/reset/{deckId:int}")]
    public async Task<IActionResult> ResetProgress(int deckId)
    {
        await _studyService.ResetProgressAsync(GetUserId(), deckId);
        return Ok(new ApiResponse<object>(true, new { message = "Progres został zresetowany" }, null));
    }
}

