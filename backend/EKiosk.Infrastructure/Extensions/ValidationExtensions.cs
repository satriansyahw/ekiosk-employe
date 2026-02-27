using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EKiosk.Infrastructure.Extensions;

public static class ValidationExtensions
{
    public static IServiceCollection AddInfrastructureValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.Load("EKiosk.Application"));
        return services;
    }
}
