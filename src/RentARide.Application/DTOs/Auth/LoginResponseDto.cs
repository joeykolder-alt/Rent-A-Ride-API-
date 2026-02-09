namespace RentARide.Application.DTOs.Auth;

public record LoginResponseDto(string Token, string Email, string Role, Guid UserId);
