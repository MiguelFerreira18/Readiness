using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace readiness.Controllers;

[ApiController]
[Route("api/author-books")]
[Authorize]
public class AuthorBooksController : ControllerBase
{
    private readonly AuthorBookService _service;

    public AuthorBooksController(AuthorBookService service)
    {
        _service = service;
    }

    [HttpPost("books/{bookId:long}/claim")]
    public async Task<IActionResult> ClaimBook(
        long bookId,
        CancellationToken cancellationToken)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!long.TryParse(userClaimId, out var userId))
        {
            return Unauthorized(new
            {
                message = "A valid authentication token is required."
            });
        }

        var result = await _service.ClaimAsync(
            userId,
            bookId,
            cancellationToken);

        return result switch
        {
            ClaimAuthorResult.Claimed or
            ClaimAuthorResult.AlreadyClaimedBySameUser => NoContent(),

            ClaimAuthorResult.BookNotFound =>
                NotFound(new { message = "Book not found." }),

            ClaimAuthorResult.UserAlreadyHasAnotherBook =>
                Conflict(new { message = "This user already claimed another book." }),

            ClaimAuthorResult.BookAlreadyClaimed =>
                Conflict(new { message = "This book already has an author claim." }),

            _ => throw new InvalidOperationException(
                $"Unexpected claim result: {result}.")
        };
    }
}