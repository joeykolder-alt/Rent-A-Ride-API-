using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentARide.API.Common;
using RentARide.Application.Common;
using RentARide.Application.DTOs.Rental;
using RentARide.Application.Interfaces;

namespace RentARide.API.Controllers;

[ApiController]
[Route("rentals")]
[Authorize]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _rentalService;
    private readonly IValidator<CreateRentalDto> _createRentalValidator;

    public RentalsController(IRentalService rentalService, IValidator<CreateRentalDto> createRentalValidator)
    {
        _rentalService = rentalService;
        _createRentalValidator = createRentalValidator;
    }

    private Guid? UserIdOrNull
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(raw, out var id) && id != Guid.Empty ? id : null;
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RentalDto>>> Create([FromBody] CreateRentalDto dto, CancellationToken cancellationToken)
    {
        if (UserIdOrNull is not { } userId)
            return Unauthorized(ApiResponse<RentalDto>.Fail("User identifier is missing or invalid."));
        var validationResult = await _createRentalValidator.ValidateAsync(dto, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _rentalService.CreateRentalAsync(userId, dto, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "NOT_FOUND")
                return NotFound(ApiResponse<RentalDto>.Fail(result.ErrorMessage ?? "Not found."));
            return BadRequest(ApiResponse<RentalDto>.Fail(result.ErrorMessage ?? "Booking failed."));
        }
        return StatusCode(201, ApiResponse<RentalDto>.Ok(result.Data!, "Rental created."));
    }

    [HttpGet("my-history")]
    public async Task<ActionResult<ApiResponse<PaginatedList<RentalDto>>>> MyHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (UserIdOrNull is not { } userId)
            return Unauthorized(ApiResponse<PaginatedList<RentalDto>>.Fail("User identifier is missing or invalid."));
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;
        var result = await _rentalService.GetMyHistoryAsync(userId, pageNumber, pageSize, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<PaginatedList<RentalDto>>.Fail(result.ErrorMessage ?? "Failed to load history."));
        return Ok(ApiResponse<PaginatedList<RentalDto>>.Ok(result.Data!));
    }
}
