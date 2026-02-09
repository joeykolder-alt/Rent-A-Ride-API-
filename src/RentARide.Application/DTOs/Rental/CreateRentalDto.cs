namespace RentARide.Application.DTOs.Rental;

public record CreateRentalDto(
    Guid VehicleId,
    DateTime StartDate,
    DateTime EndDate,
    List<Guid>? AmenityIds);
