using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARide.Domain.Entities;

namespace RentARide.Infrastructure.Data.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Model).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Year).IsRequired();
        builder.Property(x => x.LicensePlate).IsRequired().HasMaxLength(20);
        builder.Property(x => x.DailyPrice).HasPrecision(18, 2);
        builder.Property(x => x.Status).IsRequired().HasConversion<string>();
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasOne(x => x.VehicleType).WithMany(x => x.Vehicles).HasForeignKey(x => x.VehicleTypeId);
        builder.HasMany(x => x.Rentals).WithOne(x => x.Vehicle).HasForeignKey(x => x.VehicleId);
        builder.HasOne(x => x.Maintenance).WithOne(x => x.Vehicle).HasForeignKey<VehicleMaintenance>(x => x.VehicleId);
    }
}
