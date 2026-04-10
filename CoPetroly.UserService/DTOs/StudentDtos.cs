using System.ComponentModel.DataAnnotations;

namespace CoPetroly.UserService.DTOs;

public record StudentDto(
    Guid Id,
    string Name,
    string Email,
    string Major,
    int Year,
    string Bio,
    List<string> Skills,
    DateTime CreatedAt
);

public record UpdateProfileDto(
    [MaxLength(100)] string? Name,
    [MaxLength(100)] string? Major,
    [Range(1, 6)] int? Year,
    [MaxLength(500)] string? Bio,
    List<string>? Skills
);
