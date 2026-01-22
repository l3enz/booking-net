using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web.Resource;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ApplicationDbContext context, ILogger<AuthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        // Log all claims for debugging
        foreach (var claim in User.Claims)
        {
            _logger.LogInformation("Claim: {Type} = {Value}", claim.Type, claim.Value);
        }

        var objectId = User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value
                       ?? User.FindFirst("oid")?.Value;

        // Try multiple claim types for email
        var email = User.FindFirst("preferred_username")?.Value
                    ?? User.FindFirst("email")?.Value
                    ?? User.FindFirst("upn")?.Value
                    ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value
                    ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value;

        var displayName = User.FindFirst("name")?.Value;

        if (string.IsNullOrEmpty(objectId))
        {
            return Unauthorized("Invalid token: missing object ID");
        }

        // If no email found, use objectId as fallback identifier
        email ??= $"{objectId}@unknown";

        var user = await _context.Users.FirstOrDefaultAsync(u => u.AzureAdObjectId == objectId);

        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                AzureAdObjectId = objectId,
                Email = email,
                DisplayName = displayName,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created new user: {Email}", user.Email);
        }
        else
        {
            user.LastLoginAt = DateTime.UtcNow;
            if (displayName != null) user.DisplayName = displayName;
            if (email != null && !email.EndsWith("@unknown")) user.Email = email;
            await _context.SaveChangesAsync();
        }

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName
        };
    }
}

public class UserDto
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
}
