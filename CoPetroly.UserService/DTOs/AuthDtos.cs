using System.ComponentModel.DataAnnotations;

namespace CoPetroly.UserService.DTOs;

public record RegisterDto(
    [Required, MaxLength(100)] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [MaxLength(100)] string Major,
    [Range(1, 6)] int Year,
    string? Bio,
    List<string>? Skills
);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponseDto(
    string Token,
    Guid UserId,
    string Name,
    string Email
);
