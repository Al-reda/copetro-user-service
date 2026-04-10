using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoPetroly.UserService.Data;
using CoPetroly.UserService.DTOs;
using CoPetroly.UserService.Models;
using CoPetroly.UserService.Services;

namespace CoPetroly.UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, AuthService auth, ILogger<AuthController> logger)
    {
        _db = db;
        _auth = auth;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await _db.Students.AnyAsync(s => s.Email == dto.Email))
        {
            _logger.LogWarning("Registration failed: email {Email} already exists", dto.Email);
            return Conflict(new { message = "Email already registered" });
        }

        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = _auth.HashPassword(dto.Password),
            Major = dto.Major,
            Year = dto.Year,
            Bio = dto.Bio ?? string.Empty,
            Skills = dto.Skills ?? new List<string>()
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        _logger.LogInformation("New user registered: {UserId} ({Email})", student.Id, student.Email);
        var token = _auth.GenerateToken(student);
        return Created($"/api/students/{student.Id}",
            new AuthResponseDto(token, student.Id, student.Name, student.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Email == dto.Email);
        if (student == null || !_auth.VerifyPassword(dto.Password, student.PasswordHash))
        {
            _logger.LogWarning("Login failed for email {Email}", dto.Email);
            return Unauthorized(new { message = "Invalid email or password" });
        }

        _logger.LogInformation("User logged in: {UserId}", student.Id);
        var token = _auth.GenerateToken(student);
        return Ok(new AuthResponseDto(token, student.Id, student.Name, student.Email));
    }
}
