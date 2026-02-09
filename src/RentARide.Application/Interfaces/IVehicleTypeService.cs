using RentARide.Application.Common;
using RentARide.Application.DTOs.Vehicle;

namespace RentARide.Application.Interfaces;

public interface IVehicleTypeService
{
    Task<ServiceResult<IReadOnlyList<VehicleTypeDto>>> GetAllCachedAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<VehicleTypeDto>> CreateAsync(string name, string? description, CancellationToken cancellationToken = default);
    Task<ServiceResult<Unit>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    void InvalidateVehicleTypesCache();
}
