using System.Text.Json;
using Microsoft.Extensions.Logging;
using RentARide.Application.Common;
using RentARide.Application.Interfaces;

namespace RentARide.Infrastructure.Services;

public class NagerDateService : INagerDateService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<NagerDateService> _logger;

    public NagerDateService(IHttpClientFactory httpClientFactory, ILogger<NagerDateService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<bool> IsPublicHolidayAsync(DateTime date, string countryCode, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient(Constants.Nager.HttpClientName);
            var year = date.Year;
            var url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/{countryCode}";
            var response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var holidays = JsonSerializer.Deserialize<List<NagerHoliday>>(json, options);
            if (holidays is null) return false;
            var dateStr = date.ToString("yyyy-MM-dd");
            return holidays.Any(h => h.Date == dateStr);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to check public holiday for {Date} in {Country}", date, countryCode);
            return false;
        }
    }

    private class NagerHoliday
    {
        public string Date { get; set; } = string.Empty; // YYYY-MM-DD
        public string Name { get; set; } = string.Empty;
    }
}
