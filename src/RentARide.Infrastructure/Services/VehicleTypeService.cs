using Mapster;
using Mapster.EFCore;
using Microsoft.EntityFrameworkCore;
using RentARide.Application.Common;
using RentARide.Application.DTOs.Vehicle;
using RentARide.Application.Interfaces;
using RentARide.Domain.Entities;

namespace RentARide.Infrastructure.Services;

public class VehicleTypeService : IVehicleTypeService
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;

    public VehicleTypeService(IApplicationDbContext db, ICacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<ServiceResult<IReadOnlyList<VehicleTypeDto>>> GetAllCachedAsync(CancellationToken cancellationToken = default)
    {
        var expiration = TimeSpan.FromMinutes(Constants.Cache.VehicleTypesExpirationMinutes);
        var list = await _cache.GetOrCreateAsync(Constants.Cache.VehicleTypesKey, async () =>
        {
            var types = await _db.VehicleTypes
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ProjectToType<VehicleTypeDto>()
                .ToListAsync(cancellationToken);
            return types;
        }, expiration, cancellationToken);

        return list is null
            ? ServiceResult<IReadOnlyList<VehicleTypeDto>>.Failure("Failed to load vehicle types.")
            : ServiceResult<IReadOnlyList<VehicleTypeDto>>.Success(list);
    }

    public async Task<ServiceResult<VehicleTypeDto>> CreateAsync(string name, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new VehicleType
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description
        };
        _db.VehicleTypes.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        InvalidateVehicleTypesCache();
        return ServiceResult<VehicleTypeDto>.Success(entity.Adapt<VehicleTypeDto>());
    }

    public async Task<ServiceResult<Unit>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.VehicleTypes.FindAsync(new object[] { id }, cancellationToken);
        if (entity is null) return ServiceResult<Unit>.NotFound("Vehicle type not found.");
        if (await _db.Vehicles.AnyAsync(v => v.VehicleTypeId == id, cancellationToken))
            return ServiceResult<Unit>.Failure("Cannot delete vehicle type that has vehicles.");
        _db.VehicleTypes.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        InvalidateVehicleTypesCache();
        return ServiceResult<Unit>.Success(default);
    }

    public void InvalidateVehicleTypesCache()
    {
        _cache.Remove(Constants.Cache.VehicleTypesKey);
    }
}
