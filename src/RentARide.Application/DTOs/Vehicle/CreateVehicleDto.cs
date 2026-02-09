using System.ComponentModel.DataAnnotations;

namespace RentARide.Application.DTOs.Vehicle;

public record CreateVehicleDto(
    [Required][MaxLength(200)] string Model,
    [Range(1900, 2100)] int Year,
    [Required][MaxLength(20)] string LicensePlate,
    decimal DailyPrice,
    [Required] Guid VehicleTypeId);
