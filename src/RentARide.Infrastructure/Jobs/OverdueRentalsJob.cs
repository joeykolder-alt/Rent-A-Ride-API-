using Microsoft.EntityFrameworkCore;
using RentARide.Application.Interfaces;
using RentARide.Domain.Enums;

namespace RentARide.Infrastructure.Jobs;

public class OverdueRentalsJob
{
    private readonly IApplicationDbContext _db;
    private readonly ILogger<OverdueRentalsJob> _logger;

    public OverdueRentalsJob(IApplicationDbContext db, ILogger<OverdueRentalsJob> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var overdue = await _db.Rentals
            .AsNoTracking()
            .Where(r => r.Status == RentalStatus.Active && r.EndDate < now)
            .Select(r => new { r.Id, r.UserId })
            .ToListAsync(cancellationToken);

        foreach (var r in overdue)
            _logger.LogWarning("Rental {RentalId} is overdue. User {UserId} has not returned the car.", r.Id, r.UserId);
    }
}
