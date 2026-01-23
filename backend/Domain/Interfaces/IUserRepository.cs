using backend.Domain.Entities;

namespace backend.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByAzureAdObjectIdAsync(string objectId, CancellationToken ct = default);
    Task<User> CreateAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
}
