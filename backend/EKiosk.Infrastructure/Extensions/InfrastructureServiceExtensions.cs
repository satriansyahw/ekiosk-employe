using EKiosk.Application.Interfaces;
using EKiosk.Infrastructure.Security;
using EKiosk.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EKiosk.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IDbService, DbService>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IAuditService, AuditService>();
        
        return services;
    }
}
