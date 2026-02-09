using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentARide.API.Common;
using RentARide.Application.DTOs.Auth;
using RentARide.Application.Interfaces;

namespace RentARide.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;

    public AuthController(IAuthService authService, IValidator<RegisterRequestDto> registerValidator, IValidator<LoginRequestDto> loginValidator)
    {
        _authService = authService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Register([FromBody] RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _registerValidator.ValidateAsync(dto, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _authService.RegisterAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<LoginResponseDto>.Fail(result.ErrorMessage ?? "Registration failed."));
        return StatusCode(201, ApiResponse<LoginResponseDto>.Ok(result.Data!, "Registered successfully."));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _loginValidator.ValidateAsync(dto, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _authService.LoginAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return Unauthorized(ApiResponse<LoginResponseDto>.Fail(result.ErrorMessage ?? "Invalid credentials."));
        return Ok(ApiResponse<LoginResponseDto>.Ok(result.Data!));
    }
}
