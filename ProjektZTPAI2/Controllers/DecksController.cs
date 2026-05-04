using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjektZTPAI2.DTOs;
using ProjektZTPAI2.Services;

namespace ProjektZTPAI2.Controllers;

[Authorize]
public class DecksController : BaseApiController
{
    private readonly IDeckService _deckService;

    public DecksController(IDeckService deckService)
    {
        _deckService = deckService;
    }


    [HttpGet("api/teacher/decks")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> GetTeacherDecks()
    {
        var result = await _deckService.GetTeacherDecksAsync(GetUserId());
        return Ok(new ApiResponse<List<DeckResponse>>(true, result, null));
    }

    [HttpPost("api/teacher/decks")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> CreateDeck([FromBody] CreateDeckRequest request)
    {
        var result = await _deckService.CreateDeckAsync(GetUserId(), request);
        return StatusCode(201, new ApiResponse<DeckDetailResponse>(true, result, null));
    }


    [HttpGet("api/decks/{deckId:int}")]
    public async Task<IActionResult> GetDeck(int deckId)
    {
        var result = await _deckService.GetDeckByIdAsync(deckId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<DeckDetailResponse>(true, result, null));
    }

    [HttpPut("api/decks/{deckId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> UpdateDeck(int deckId, [FromBody] UpdateDeckRequest request)
    {
        var result = await _deckService.UpdateDeckAsync(deckId, GetUserId(), GetUserRole(), request);
        return Ok(new ApiResponse<DeckDetailResponse>(true, result, null));
    }

    [HttpDelete("api/decks/{deckId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> DeleteDeck(int deckId)
    {
        await _deckService.DeleteDeckAsync(deckId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Zestaw został usunięty" }, null));
    }


    [HttpGet("api/decks/{deckId:int}/cards")]
    public async Task<IActionResult> GetCards(int deckId)
    {
        var result = await _deckService.GetCardsAsync(deckId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<CardResponse>>(true, result, null));
    }

    [HttpPost("api/decks/{deckId:int}/cards")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> CreateCard(int deckId, [FromBody] CreateCardRequest request)
    {
        var result = await _deckService.CreateCardAsync(deckId, GetUserId(), GetUserRole(), request);
        return StatusCode(201, new ApiResponse<CardResponse>(true, result, null));
    }

    [HttpPut("api/decks/{deckId:int}/cards/{cardId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> UpdateCard(int deckId, int cardId, [FromBody] UpdateCardRequest request)
    {
        var result = await _deckService.UpdateCardAsync(deckId, cardId, GetUserId(), GetUserRole(), request);
        return Ok(new ApiResponse<CardResponse>(true, result, null));
    }

    [HttpDelete("api/decks/{deckId:int}/cards/{cardId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> DeleteCard(int deckId, int cardId)
    {
        await _deckService.DeleteCardAsync(deckId, cardId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Fiszka została usunięta" }, null));
    }


    [HttpGet("api/classes/{classId:int}/decks")]
    public async Task<IActionResult> GetClassDecks(int classId)
    {
        var result = await _deckService.GetClassDecksAsync(classId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<List<DeckResponse>>(true, result, null));
    }

    [HttpPost("api/classes/{classId:int}/decks")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> AssignDeck(int classId, [FromBody] AssignDeckRequest request)
    {
        await _deckService.AssignDeckToClassAsync(classId, request.DeckId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Zestaw przypisany do klasy" }, null));
    }

    [HttpPut("api/classes/{classId:int}/decks")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> AssignMultipleDecks(int classId, [FromBody] AssignMultipleDecksRequest request)
    {
        await _deckService.AssignMultipleDecksToClassAsync(classId, request.DeckIds, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Zestawy zostały przypisane do klasy" }, null));
    }

    [HttpDelete("api/classes/{classId:int}/decks/{deckId:int}")]
    [Authorize(Roles = "teacher,admin")]
    public async Task<IActionResult> UnassignDeck(int classId, int deckId)
    {
        await _deckService.UnassignDeckFromClassAsync(classId, deckId, GetUserId(), GetUserRole());
        return Ok(new ApiResponse<object>(true, new { message = "Zestaw odpięty od klasy" }, null));
    }
}

public record AssignDeckRequest(int DeckId);
public record AssignMultipleDecksRequest(int[] DeckIds);

