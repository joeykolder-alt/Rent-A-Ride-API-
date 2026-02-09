using Mapster;
using Microsoft.EntityFrameworkCore;
using RentARide.Application.Common;
using RentARide.Application.DTOs.Rental;
using RentARide.Application.Interfaces;
using RentARide.Domain.Entities;
using RentARide.Domain.Enums;

namespace RentARide.Infrastructure.Services;

public class RentalService : IRentalService
{
    private readonly IApplicationDbContext _db;
    private readonly INagerDateService _nagerDate;

    public RentalService(IApplicationDbContext db, INagerDateService nagerDate)
    {
        _db = db;
        _nagerDate = nagerDate;
    }

    public async Task<ServiceResult<RentalDto>> CreateRentalAsync(Guid userId, CreateRentalDto dto, CancellationToken cancellationToken = default)
    {
        var vehicle = await _db.Vehicles
            .Include(v => v.VehicleType)
            .FirstOrDefaultAsync(v => v.Id == dto.VehicleId, cancellationToken);
        if (vehicle is null) return ServiceResult<RentalDto>.NotFound("Vehicle not found.");
        if (vehicle.Status != VehicleStatus.Available)
            return ServiceResult<RentalDto>.Failure("Vehicle is not available for rental.");

        var hasOverlap = await _db.Rentals
            .AnyAsync(r => r.VehicleId == dto.VehicleId
                && r.Status == RentalStatus.Active
                && r.StartDate < dto.EndDate
                && r.EndDate > dto.StartDate,
                cancellationToken);
        if (hasOverlap)
            return ServiceResult<RentalDto>.Failure("Vehicle is already rented for the selected dates.");

        var days = (int)(dto.EndDate - dto.StartDate).TotalDays;
        if (days < 1) return ServiceResult<RentalDto>.Failure("Rental period must be at least one day.");

        var basePrice = days * vehicle.DailyPrice;
        decimal amenitiesTotal = 0;
        List<Amenity>? amenities = null;
        if (dto.AmenityIds is { Count: > 0 })
        {
            amenities = await _db.Amenities
                .Where(a => dto.AmenityIds.Contains(a.Id))
                .ToListAsync(cancellationToken);
            amenitiesTotal = amenities.Sum(a => a.Price);
        }

        var subtotal = basePrice + amenitiesTotal;
        var isHoliday = await _nagerDate.IsPublicHolidayAsync(dto.StartDate, Constants.Nager.CountryCode, cancellationToken);
        var totalPrice = isHoliday
            ? subtotal * (1 + Constants.Nager.HolidaySurchargePercent / 100m)
            : subtotal;

        var rental = new Rental
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            VehicleId = dto.VehicleId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TotalPrice = totalPrice,
            Status = RentalStatus.Active
        };
        _db.Rentals.Add(rental);
        await _db.SaveChangesAsync(cancellationToken);

        if (amenities is { Count: > 0 })
        {
            foreach (var a in amenities)
                _db.RentalAmenities.Add(new RentalAmenity { Id = Guid.NewGuid(), RentalId = rental.Id, AmenityId = a.Id });
            await _db.SaveChangesAsync(cancellationToken);
        }

        var withDetails = await _db.Rentals
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Include(r => r.RentalAmenities).ThenInclude(ra => ra.Amenity)
            .FirstAsync(r => r.Id == rental.Id, cancellationToken);

        return ServiceResult<RentalDto>.Success(withDetails.Adapt<RentalDto>());
    }

    public async Task<ServiceResult<PaginatedList<RentalDto>>> GetMyHistoryAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Rentals
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Include(r => r.RentalAmenities).ThenInclude(ra => ra.Amenity)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartDate);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new RentalDto(
                r.Id,
                r.StartDate,
                r.EndDate,
                r.TotalPrice,
                r.Status.ToString(),
                r.Vehicle.Model,
                r.RentalAmenities.Select(ra => new RentalAmenityDto(ra.Amenity.Id, ra.Amenity.Name, ra.Amenity.Price)).ToList()))
            .ToListAsync(cancellationToken);

        var list = new PaginatedList<RentalDto>(items, total, pageNumber, pageSize);
        return ServiceResult<PaginatedList<RentalDto>>.Success(list);
    }
}
