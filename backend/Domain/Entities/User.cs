namespace backend.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string AzureAdObjectId { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}
