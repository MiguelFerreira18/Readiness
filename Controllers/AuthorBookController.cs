using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace readiness.Controllers;

[ApiController]
[Route("api/author-books")]
[Authorize(Roles = nameof(Role.Administrator))]
public sealed class AuthorBooksController : ControllerBase
{
    private readonly AuthorBookService _service;

    public AuthorBooksController(AuthorBookService service)
    {
        _service = service;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignAuthor(
        [FromBody] AssignAuthorRequestDto request)
    {
        var result = await _service.AssignAsync(
            request.UserId,
            request.BookId);

        return result switch
        {
            AssignAuthorResult.Assigned or
            AssignAuthorResult.AlreadyAssigned => NoContent(),
            AssignAuthorResult.UserNotFound or
            AssignAuthorResult.BookNotFound =>
                NotFound(new { message = "User or book not found." }),
            AssignAuthorResult.AdministratorCannotBeAssigned =>
                Conflict(new
                {
                    message = "An Administrator cannot be changed to the author role."
                }),
            AssignAuthorResult.AssignmentConflict =>
                Conflict(new
                {
                    message = "The assignment conflicts with another request."
                }),

            _ => throw new InvalidOperationException(
                $"Unexpected assignment result: {result}.")
        };
    }
}
