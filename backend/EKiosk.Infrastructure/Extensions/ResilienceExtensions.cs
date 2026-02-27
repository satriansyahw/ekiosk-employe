using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;
using Microsoft.EntityFrameworkCore;

namespace EKiosk.Infrastructure.Extensions;

public static class ResilienceExtensions
{
    public static IServiceCollection AddInfrastructureResilience(this IServiceCollection services)
    {
        var retryPolicy = Policy
            .Handle<DbUpdateException>()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

        services.AddSingleton<AsyncRetryPolicy>(retryPolicy);
        
        return services;
    }
}
