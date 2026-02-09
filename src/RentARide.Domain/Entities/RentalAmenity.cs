using RentARide.Domain.Common;

namespace RentARide.Domain.Entities;

public class RentalAmenity : BaseEntity
{
    public Guid RentalId { get; set; }
    public Rental Rental { get; set; } = null!;

    public Guid AmenityId { get; set; }
    public Amenity Amenity { get; set; } = null!;
}
