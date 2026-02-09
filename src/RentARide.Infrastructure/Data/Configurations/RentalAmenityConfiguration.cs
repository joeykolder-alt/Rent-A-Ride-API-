using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentARide.Domain.Entities;

namespace RentARide.Infrastructure.Data.Configurations;

public class RentalAmenityConfiguration : IEntityTypeConfiguration<RentalAmenity>
{
    public void Configure(EntityTypeBuilder<RentalAmenity> builder)
    {
        builder.ToTable("RentalAmenities");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.RentalId, x.AmenityId }).IsUnique();
        builder.HasOne(x => x.Rental).WithMany(x => x.RentalAmenities).HasForeignKey(x => x.RentalId);
        builder.HasOne(x => x.Amenity).WithMany(x => x.RentalAmenities).HasForeignKey(x => x.AmenityId);
    }
}
