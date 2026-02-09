using System.ComponentModel.DataAnnotations;

namespace RentARide.Application.DTOs.Auth;

public record RegisterRequestDto(
    [Required][MaxLength(100)] string FirstName,
    [Required][MaxLength(100)] string LastName,
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Password);
