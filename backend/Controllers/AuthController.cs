using backend.Application.DTOs;
using backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserService userService, ILogger<AuthController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct)
    {
        var claims = ExtractUserClaims();

        // Log claims for debugging (can be removed in production)
        _logger.LogDebug("User claims: ObjectId={ObjectId}, Email={Email}, DisplayName={DisplayName}",
            claims.ObjectId, claims.Email, claims.DisplayName);

        var result = await _userService.GetOrCreateUserAsync(claims, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCode switch
            {
                "INVALID_TOKEN" => Unauthorized(new { error = result.Error, code = result.ErrorCode }),
                _ => BadRequest(new { error = result.Error, code = result.ErrorCode })
            };
        }

        return Ok(result.Value);
    }

    private UserClaimsDto ExtractUserClaims()
    {
        var objectId = User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value
                       ?? User.FindFirst("oid")?.Value;

        var email = User.FindFirst("preferred_username")?.Value
                    ?? User.FindFirst("email")?.Value
                    ?? User.FindFirst("upn")?.Value
                    ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value
                    ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value;

        var displayName = User.FindFirst("name")?.Value;

        return new UserClaimsDto(objectId, email, displayName);
    }
}
