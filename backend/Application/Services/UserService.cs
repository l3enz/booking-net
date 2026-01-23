using backend.Application.DTOs;
using backend.Application.Interfaces;
using backend.Domain.Entities;
using backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace backend.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Result<UserDto>> GetOrCreateUserAsync(UserClaimsDto claims, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(claims.ObjectId))
        {
            return Result<UserDto>.Failure("Invalid token: missing object ID", "INVALID_TOKEN");
        }

        var email = claims.Email ?? $"{claims.ObjectId}@unknown";

        var user = await _userRepository.GetByAzureAdObjectIdAsync(claims.ObjectId, ct);

        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                AzureAdObjectId = claims.ObjectId,
                Email = email,
                DisplayName = claims.DisplayName,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user, ct);
            _logger.LogInformation("Created new user: {Email}", user.Email);
        }
        else
        {
            user.LastLoginAt = DateTime.UtcNow;
            if (claims.DisplayName != null) user.DisplayName = claims.DisplayName;
            if (!string.IsNullOrEmpty(claims.Email) && !claims.Email.EndsWith("@unknown"))
            {
                user.Email = claims.Email;
            }

            await _userRepository.UpdateAsync(user, ct);
        }

        return Result<UserDto>.Success(new UserDto(user.Id, user.Email, user.DisplayName));
    }
}
