using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using readiness.mapper;
using readiness.service;

namespace readiness.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookService _service;
    public BookController(IBookService service) => _service = service;

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<BookResponse>> Create(CreateBookRequest request)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
            return Unauthorized(new { message = "A valid authentication token is required." });
        
        string roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!Enum.TryParse<Role>(roleClaim, ignoreCase: true, out var role) || role != Role.Administrator)
            return Forbid();
        
        var categories = new List<CategoryType>();
        if (request.Categories is not null)
        {
            foreach (string raw in request.Categories)
            {
                if (Enum.TryParse<CategoryType>(raw, ignoreCase: true, out CategoryType parsedCategory))
                {
                    categories.Add(parsedCategory);
                }
            }
        }
        
        Book entityToSave = request.ToEntity();
        entityToSave.Categories = categories.Select(c => c.ToEntity()).ToList();
        
        var created = await _service.CreateAsync(entityToSave, userId);
        if (created is null)
            return Conflict(new { message = "A book with this ISBN already exists." });

        return Created($"/api/books/{created.Id}", created);
    }
    
    [HttpGet]
    public async Task<ActionResult<List<BookResponse>>> GetAll()
    {
         List <BookResponse> response = await _service.GetAllAsync();
        return Ok(response);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponse>> GetById(long id)
    {
        var book = await _service.GetByIdAsync(id);
        
        if (book is null) 
            return NotFound(new { message = "Book not found." });

        return Ok(book);
    }
    
    
    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<BookResponse>> Update(long id, UpdateBookRequest request)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
            return Unauthorized(new { message = "A valid authentication token is required." });
        
        string roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!Enum.TryParse<Role>(roleClaim, ignoreCase: true, out var role) || role != Role.Administrator)
            return Forbid();

        Book entityToSave = request.ToEntity();
        entityToSave.Id = id;
        var updated = await _service.UpdateAsync(entityToSave);
        
        if (updated is null)
            return NotFound(new { message = "Book not found." });

        return Ok(updated);
    }


}