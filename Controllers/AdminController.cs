using System.Security.Claims;
using readiness.mapper;
using readiness.service;

namespace readiness.Controllers;

using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IAdminService _service;

    public AdminController(IAdminService service) => _service = service;
    
    
    [HttpPatch("block/{id}")]
    public async Task<ActionResult<string>> Block(long id)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
            return Unauthorized(new { message = "A valid authentication token is required." });
        
        string roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!Enum.TryParse<Role>(roleClaim, ignoreCase: true, out var role) || role != Role.Administrator)
            return Forbid();
        
        bool blockedUser = await _service.BlockUser(id);
        
        if(!blockedUser) return NotFound("User to Block not found");

        return Ok("User was blocked");
    }
    
    [HttpPatch("unblock/{id}")]
    public async Task<ActionResult<string>> Unblock(long id)
    {
        var userClaimId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!long.TryParse(userClaimId, out var userId))
            return Unauthorized(new { message = "A valid authentication token is required." });
        
        string roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!Enum.TryParse<Role>(roleClaim, ignoreCase: true, out var role) || role != Role.Administrator)
            return Forbid();
        
        bool result = await _service.UnblockUser(id);
        
        if(!result) return NotFound("User to Unblock not found");

        return Ok("User was unblocked");
    }
}