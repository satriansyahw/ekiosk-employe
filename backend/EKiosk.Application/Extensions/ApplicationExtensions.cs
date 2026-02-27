using EKiosk.Application.UseCases.Auth;
using EKiosk.Application.UseCases.Employees;
using EKiosk.Application.UseCases.HSE;
using EKiosk.Application.UseCases.Operations;
using Microsoft.Extensions.DependencyInjection;

namespace EKiosk.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationUseCases(this IServiceCollection services)
    {
        // Auth
        services.AddScoped<AuthenticateUserUseCase>();
        
        // Employee
        services.AddScoped<GetEmployeeProfileUseCase>();
        services.AddScoped<GetPayslipsUseCase>();
        
        // HSE
        services.AddScoped<SubmitHazardReportUseCase>();

        // Operations
        services.AddScoped<ClaimMealVoucherUseCase>();
        
        return services;
    }
}
