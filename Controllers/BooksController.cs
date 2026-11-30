using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace readiness.Controllers;

[ApiController]
[Route("api/books")]
[AllowAnonymous]
public class BooksController : ControllerBase
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookSearchResponseDto>>> Search(
        [FromQuery] string? query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest(new
            {
                message = "A search term is required."
            });
        }

        if (query.Trim().Length > 100)
        {
            return BadRequest(new
            {
                message = "The search term cannot exceed 100 characters."
            });
        }

        var books = await _service.SearchAsync(query, cancellationToken);
        return Ok(books);
    }
}