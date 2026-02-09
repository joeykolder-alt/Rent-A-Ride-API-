using RentARide.Domain.Common;
using RentARide.Domain.Enums;

namespace RentARide.Domain.Entities;

public class Rental : BaseEntity, IAuditable
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public RentalStatus Status { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public ICollection<RentalAmenity> RentalAmenities { get; set; } = new List<RentalAmenity>();
}
