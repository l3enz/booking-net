using backend.Application.DTOs;

namespace backend.Application.Interfaces;

public interface IUserService
{
    Task<Result<UserDto>> GetOrCreateUserAsync(UserClaimsDto claims, CancellationToken ct = default);
}
