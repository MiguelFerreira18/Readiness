using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using readiness.model;
using readiness.service;

namespace readiness.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserBookController : ControllerBase
{
    private readonly BookService _bookService;

    public UserBookController(BookService bookService)
    {
        _bookService = bookService;
    }

    // --- ALTERAR ESTADO ---

    [HttpPost("status")]
    public async Task<IActionResult> SetStatus([FromBody] UserBookStatusDto dto)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        await _bookService.SetBookStatusAsync(userId, dto.BookId, dto.Status);
        return Ok("Estado atualizado com sucesso!");
    }

    [HttpDelete("status")]
    public async Task<IActionResult> RemoveStatus([FromBody] UserBookStatusDto dto)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        await _bookService.RemoveBookStatusAsync(userId, dto.BookId, dto.Status);
        return Ok("Estado removido com sucesso!");
    }

    // --- CONSULTAS (GETs) ---

    [HttpGet("wish")]
    public async Task<IActionResult> GetAllWishes()
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        return Ok(await _bookService.GetAllWishesAsync(userId));
    }

    [HttpGet("read")]
    public async Task<IActionResult> GetAllReadBooks()
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        return Ok(await _bookService.GetAllReadBooksAsync(userId));
    }

    [HttpGet("toread")]
    public async Task<IActionResult> GetAllToReadBooks()
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        return Ok(await _bookService.GetAllToReadBooksAsync(userId));
    }
}

// --- DTO  ---
public class UserBookStatusDto
{
    public long BookId { get; set; }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ReadingStatus Status { get; set; }
}