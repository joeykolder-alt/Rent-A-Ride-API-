namespace RentARide.Application.DTOs.Rental;

public record RentalDto(
    Guid Id,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalPrice,
    string Status,
    string VehicleModel,
    List<RentalAmenityDto> Amenities);

public record RentalAmenityDto(Guid Id, string Name, decimal Price);
