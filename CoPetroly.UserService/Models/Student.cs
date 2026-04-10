using System.ComponentModel.DataAnnotations;

namespace CoPetroly.UserService.Models;

public class Student
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Major { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Year { get; set; }

    [MaxLength(500)]
    public string Bio { get; set; } = string.Empty;

    public List<string> Skills { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
