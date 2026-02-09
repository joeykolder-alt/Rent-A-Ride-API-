using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentARide.API.Common;
using RentARide.Application.Common;
using RentARide.Application.DTOs.Vehicle;
using RentARide.Application.Interfaces;

namespace RentARide.API.Controllers;

[ApiController]
[Route("vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly IValidator<CreateVehicleDto> _createVehicleValidator;
    private readonly IValidator<UpdateVehiclePriceDto> _updatePriceValidator;
    private readonly IValidator<CreateVehicleTypeRequest> _createTypeValidator;

    public VehiclesController(IVehicleService vehicleService, IVehicleTypeService vehicleTypeService,
        IValidator<CreateVehicleDto> createVehicleValidator, IValidator<UpdateVehiclePriceDto> updatePriceValidator,
        IValidator<CreateVehicleTypeRequest> createTypeValidator)
    {
        _vehicleService = vehicleService;
        _vehicleTypeService = vehicleTypeService;
        _createVehicleValidator = createVehicleValidator;
        _updatePriceValidator = updatePriceValidator;
        _createTypeValidator = createTypeValidator;
    }

    [HttpPost]
    [Authorize(Roles = Constants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<VehicleDto>>> Create([FromBody] CreateVehicleDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _createVehicleValidator.ValidateAsync(dto, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _vehicleService.CreateAsync(dto, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "NOT_FOUND")
                return NotFound(ApiResponse<VehicleDto>.Fail(result.ErrorMessage ?? "Not found."));
            return BadRequest(ApiResponse<VehicleDto>.Fail(result.ErrorMessage ?? "Invalid request."));
        }
        return StatusCode(201, ApiResponse<VehicleDto>.Ok(result.Data!, "Vehicle created."));
    }

    [HttpPut("{id:guid}/price")]
    [Authorize(Roles = Constants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<VehicleDto>>> UpdatePrice(Guid id, [FromBody] UpdateVehiclePriceDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _updatePriceValidator.ValidateAsync(dto, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _vehicleService.UpdatePriceAsync(id, dto, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(ApiResponse<VehicleDto>.Fail(result.ErrorMessage ?? "Vehicle not found."));
        return Ok(ApiResponse<VehicleDto>.Ok(result.Data!));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Constants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _vehicleService.SoftDeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(ApiResponse<object>.Fail(result.ErrorMessage ?? "Vehicle not found."));
        return Ok(ApiResponse<object>.Ok(null, "Vehicle deleted."));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PaginatedList<VehicleDto>>>> Browse([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;
        var result = await _vehicleService.BrowseAsync(pageNumber, pageSize, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<PaginatedList<VehicleDto>>.Fail(result.ErrorMessage ?? "Failed to load vehicles."));
        return Ok(ApiResponse<PaginatedList<VehicleDto>>.Ok(result.Data!));
    }

    [HttpGet("types")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<VehicleTypeDto>>>> GetTypes(CancellationToken cancellationToken)
    {
        var result = await _vehicleTypeService.GetAllCachedAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<IReadOnlyList<VehicleTypeDto>>.Fail(result.ErrorMessage ?? "Failed to load vehicle types."));
        return Ok(ApiResponse<IReadOnlyList<VehicleTypeDto>>.Ok(result.Data!));
    }

    [HttpPost("types")]
    [Authorize(Roles = Constants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<VehicleTypeDto>>> CreateType([FromBody] CreateVehicleTypeRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _createTypeValidator.ValidateAsync(request, this, cancellationToken);
        if (validationResult != null) return validationResult;
        var result = await _vehicleTypeService.CreateAsync(request.Name, request.Description, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse<VehicleTypeDto>.Fail(result.ErrorMessage ?? "Failed to create vehicle type."));
        return StatusCode(201, ApiResponse<VehicleTypeDto>.Ok(result.Data!, "Vehicle type created."));
    }

    [HttpDelete("types/{id:guid}")]
    [Authorize(Roles = Constants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteType(Guid id, CancellationToken cancellationToken)
    {
        var result = await _vehicleTypeService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.ErrorCode == "NOT_FOUND")
                return NotFound(ApiResponse<object>.Fail(result.ErrorMessage ?? "Vehicle type not found."));
            return BadRequest(ApiResponse<object>.Fail(result.ErrorMessage ?? "Cannot delete."));
        }
        return Ok(ApiResponse<object>.Ok(null, "Vehicle type deleted."));
    }
}

public record CreateVehicleTypeRequest(string Name, string? Description);
