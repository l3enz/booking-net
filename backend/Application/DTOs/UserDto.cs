namespace backend.Application.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string? DisplayName
);

public record UserClaimsDto(
    string? ObjectId,
    string? Email,
    string? DisplayName
);
