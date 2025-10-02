using Framna.Application.Common.Interfaces;
using Framna.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using System.Reflection;

namespace Framna.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // add automapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Register an HttpClient for a typed service and add it to DI, furthermore inject an preconfigured HttpClient into its ctor
        var openWeatherMapServiceBaseUri = configuration["OpenWeatherMap:BaseUri"];
        if(string.IsNullOrEmpty(openWeatherMapServiceBaseUri)) throw new ArgumentNullException($"{nameof(openWeatherMapServiceBaseUri)} is null/empty");
        
        services.AddHttpClient<IOpenWeatherMapService, OpenWeatherMapService>(client =>
        {
            client.BaseAddress = new Uri(openWeatherMapServiceBaseUri);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.Timeout = TimeSpan.FromSeconds(30);
        })
            .AddTransientHttpErrorPolicy(policy => policy.WaitAndRetryAsync(3, retry => TimeSpan.FromSeconds(retry))) // retries failed requests
            .AddTransientHttpErrorPolicy(policy => policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30))); // if retries fails 5 times, this will block calls for 30 sec

        services.AddMemoryCache();
        
        services.AddSingleton<ICacheService, InMemoryCacheService>();
        
        return services;
    }
}
