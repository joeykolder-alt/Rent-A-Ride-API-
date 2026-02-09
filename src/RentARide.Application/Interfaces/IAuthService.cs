using RentARide.Application.Common;
using RentARide.Application.DTOs.Auth;

namespace RentARide.Application.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
}
