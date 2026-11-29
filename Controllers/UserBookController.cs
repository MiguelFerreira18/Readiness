using System.IdentityModel.Tokens.Jwt;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace readiness.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserBookController : ControllerBase
{
    private readonly UserBookService _userBookService;

    public UserBookController(UserBookService userBookService)
    {
        _userBookService = userBookService;
    }

    // --- ALTERAR ESTADO ---

    [HttpPost("status")]
    public async Task<IActionResult> SetStatus([FromBody] UserBookRequest dto)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        await _userBookService.SetBookStatusAsync(userId, dto.BookId, dto.Status);
        return Ok("Status updated successfully!");
    }

    [HttpDelete("status")]
    public async Task<IActionResult> RemoveStatus([FromBody] UserBookRequest dto)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        await _userBookService.RemoveBookStatusAsync(userId, dto.BookId, dto.Status);
        return NoContent();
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

        return Ok(await _userBookService.GetAllWishesAsync(userId));
    }

    [HttpGet("read")]
    public async Task<IActionResult> GetAllReadBooks()
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        return Ok(await _userBookService.GetAllReadBooksAsync(userId));
    }

    [HttpGet("toread")]
    public async Task<IActionResult> GetAllToReadBooks()
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new { message = "A valid authentication token is required." });
        }

        return Ok(await _userBookService.GetAllToReadBooksAsync(userId));
    }
}
