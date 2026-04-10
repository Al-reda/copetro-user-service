using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CoPetroly.UserService.Data;
using CoPetroly.UserService.DTOs;

namespace CoPetroly.UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(AppDbContext db, ILogger<StudentsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentDto>>> GetAll(
        [FromQuery] string? major,
        [FromQuery] string? skill,
        [FromQuery] int? year)
    {
        var query = _db.Students.AsQueryable();
        if (!string.IsNullOrEmpty(major))
            query = query.Where(s => s.Major.ToLower().Contains(major.ToLower()));
        if (!string.IsNullOrEmpty(skill))
            query = query.Where(s => s.Skills.Contains(skill));
        if (year.HasValue)
            query = query.Where(s => s.Year == year.Value);

        var students = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
        _logger.LogInformation("Listed {Count} students", students.Count);

        return Ok(students.Select(s => new StudentDto(
            s.Id, s.Name, s.Email, s.Major, s.Year, s.Bio, s.Skills, s.CreatedAt
        )).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentDto>> GetById(Guid id)
    {
        var s = await _db.Students.FindAsync(id);
        if (s == null) return NotFound(new { message = "Student not found" });

        return Ok(new StudentDto(s.Id, s.Name, s.Email, s.Major, s.Year, s.Bio, s.Skills, s.CreatedAt));
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<ActionResult<StudentDto>> UpdateProfile(UpdateProfileDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var s = await _db.Students.FindAsync(userId);
        if (s == null) return NotFound();

        if (dto.Name != null) s.Name = dto.Name;
        if (dto.Major != null) s.Major = dto.Major;
        if (dto.Year.HasValue) s.Year = dto.Year.Value;
        if (dto.Bio != null) s.Bio = dto.Bio;
        if (dto.Skills != null) s.Skills = dto.Skills;
        s.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        _logger.LogInformation("Profile updated for {UserId}", userId);

        return Ok(new StudentDto(s.Id, s.Name, s.Email, s.Major, s.Year, s.Bio, s.Skills, s.CreatedAt));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<StudentDto>> GetMyProfile()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var s = await _db.Students.FindAsync(userId);
        if (s == null) return NotFound();

        return Ok(new StudentDto(s.Id, s.Name, s.Email, s.Major, s.Year, s.Bio, s.Skills, s.CreatedAt));
    }
}
