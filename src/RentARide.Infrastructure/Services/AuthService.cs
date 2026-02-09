using RentARide.Application.Common;
using RentARide.Application.DTOs.Auth;
using RentARide.Application.Interfaces;
using RentARide.Domain.Entities;
using RentARide.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace RentARide.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(IApplicationDbContext db, IJwtTokenGenerator jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<ServiceResult<LoginResponseDto>> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Users.AnyAsync(u => u.Email == dto.Email, cancellationToken);
        if (exists)
            return ServiceResult<LoginResponseDto>.Failure("Email is already registered.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Customer
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role.ToString());
        return ServiceResult<LoginResponseDto>.Success(new LoginResponseDto(token, user.Email, user.Role.ToString(), user.Id));
    }

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email, cancellationToken);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role.ToString());
        return ServiceResult<LoginResponseDto>.Success(new LoginResponseDto(token, user.Email, user.Role.ToString(), user.Id));
    }
}
