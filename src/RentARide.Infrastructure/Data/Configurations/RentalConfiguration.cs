using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARide.Domain.Entities;

namespace RentARide.Infrastructure.Data.Configurations;

public class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.ToTable("Rentals");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TotalPrice).HasPrecision(18, 2);
        builder.Property(x => x.Status).IsRequired().HasConversion<string>();
        builder.HasOne(x => x.User).WithMany(x => x.Rentals).HasForeignKey(x => x.UserId);
        builder.HasOne(x => x.Vehicle).WithMany(x => x.Rentals).HasForeignKey(x => x.VehicleId);
        builder.HasMany(x => x.RentalAmenities).WithOne(x => x.Rental).HasForeignKey(x => x.RentalId);
    }
}
