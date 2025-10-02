using Framna.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Framna.Infrastructure.Services;

public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    public InMemoryCacheService(IMemoryCache cache) => _cache = cache;
    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) =>
        Task.FromResult(_cache.TryGetValue(key, out T? value) ? value : default);

    public Task SetAsync<T>(string key, T value, TimeSpan timeSpan, CancellationToken cancellationToken = default)
    {
        _cache.Set(key, value, timeSpan);
        return Task.CompletedTask;
    }
}
