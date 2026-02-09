using Mapster;
using Mapster.EFCore;
using Microsoft.EntityFrameworkCore;
using RentARide.Application.Common;
using RentARide.Application.DTOs.Vehicle;
using RentARide.Application.Interfaces;
using RentARide.Domain.Entities;
using RentARide.Domain.Enums;

namespace RentARide.Infrastructure.Services;

public class VehicleService : IVehicleService
{
    private readonly IApplicationDbContext _db;

    public VehicleService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<VehicleDto>> CreateAsync(CreateVehicleDto dto, CancellationToken cancellationToken = default)
    {
        var typeExists = await _db.VehicleTypes.AnyAsync(t => t.Id == dto.VehicleTypeId, cancellationToken);
        if (!typeExists) return ServiceResult<VehicleDto>.NotFound("Vehicle type not found.");

        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            Model = dto.Model,
            Year = dto.Year,
            LicensePlate = dto.LicensePlate,
            DailyPrice = dto.DailyPrice,
            VehicleTypeId = dto.VehicleTypeId,
            Status = VehicleStatus.Available
        };
        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync(cancellationToken);

        var loaded = await _db.Vehicles.AsNoTracking().Include(v => v.VehicleType).FirstAsync(v => v.Id == vehicle.Id, cancellationToken);
        return ServiceResult<VehicleDto>.Success(loaded.Adapt<VehicleDto>());
    }

    public async Task<ServiceResult<VehicleDto>> UpdatePriceAsync(Guid id, UpdateVehiclePriceDto dto, CancellationToken cancellationToken = default)
    {
        var vehicle = await _db.Vehicles.Include(v => v.VehicleType).FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
        if (vehicle is null) return ServiceResult<VehicleDto>.NotFound("Vehicle not found.");

        vehicle.DailyPrice = dto.DailyPrice;
        await _db.SaveChangesAsync(cancellationToken);

        return ServiceResult<VehicleDto>.Success(vehicle.Adapt<VehicleDto>());
    }

    public async Task<ServiceResult<Unit>> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _db.Vehicles.FindAsync(new object[] { id }, cancellationToken);
        if (vehicle is null) return ServiceResult<Unit>.NotFound("Vehicle not found.");

        _db.Vehicles.Remove(vehicle);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<Unit>.Success(default);
    }

    public async Task<ServiceResult<PaginatedList<VehicleDto>>> BrowseAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Vehicles.AsNoTracking().Include(v => v.VehicleType);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(v => v.Model)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ProjectToType<VehicleDto>()
            .ToListAsync(cancellationToken);

        var list = new PaginatedList<VehicleDto>(items, total, pageNumber, pageSize);
        return ServiceResult<PaginatedList<VehicleDto>>.Success(list);
    }
}
