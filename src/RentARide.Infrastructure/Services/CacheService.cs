using Microsoft.Extensions.Caching.Memory;
using RentARide.Application.Interfaces;

namespace RentARide.Infrastructure.Services;

public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public CacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<T?> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        if (_cache.TryGetValue(key, out T? cached))
            return cached;

        var value = await factory();
        if (value is null) return null;

        var options = new MemoryCacheEntryOptions();
        if (expiration.HasValue)
            options.SetAbsoluteExpiration(expiration.Value);

        _cache.Set(key, value, options);
        return value;
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
    }
}
