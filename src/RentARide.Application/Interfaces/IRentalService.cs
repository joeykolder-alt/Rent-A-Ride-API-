using RentARide.Application.Common;
using RentARide.Application.DTOs.Rental;

namespace RentARide.Application.Interfaces;

public interface IRentalService
{
    Task<ServiceResult<RentalDto>> CreateRentalAsync(Guid userId, CreateRentalDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<PaginatedList<RentalDto>>> GetMyHistoryAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
