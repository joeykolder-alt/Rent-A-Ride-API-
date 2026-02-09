using RentARide.Domain.Common;
using RentARide.Domain.Enums;

namespace RentARide.Domain.Entities;

public class Vehicle : BaseEntity, ISoftDeletable
{
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public decimal DailyPrice { get; set; }
    public VehicleStatus Status { get; set; }

    public Guid VehicleTypeId { get; set; }
    public VehicleType VehicleType { get; set; } = null!;

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    public VehicleMaintenance? Maintenance { get; set; }
}
