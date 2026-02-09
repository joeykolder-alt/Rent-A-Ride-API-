using Mapster;
using RentARide.Application.DTOs.Rental;
using RentARide.Domain.Entities;

namespace RentARide.Application.Mappings;

public class RentalMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Rental, RentalDto>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.VehicleModel, s => s.Vehicle.Model)
            .Map(d => d.Amenities, s => s.RentalAmenities.Select(ra => new RentalAmenityDto(ra.Amenity.Id, ra.Amenity.Name, ra.Amenity.Price)).ToList());
    }
}
