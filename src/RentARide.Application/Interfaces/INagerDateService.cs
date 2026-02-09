namespace RentARide.Application.Interfaces;

public interface INagerDateService
{
    Task<bool> IsPublicHolidayAsync(DateTime date, string countryCode, CancellationToken cancellationToken = default);
}
