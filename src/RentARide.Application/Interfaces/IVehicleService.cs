using RentARide.Application.Common;
using RentARide.Application.DTOs.Vehicle;

namespace RentARide.Application.Interfaces;

public interface IVehicleService
{
    Task<ServiceResult<VehicleDto>> CreateAsync(CreateVehicleDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<VehicleDto>> UpdatePriceAsync(Guid id, UpdateVehiclePriceDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<Unit>> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<PaginatedList<VehicleDto>>> BrowseAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
