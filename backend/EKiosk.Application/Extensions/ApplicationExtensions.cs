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
        services.AddScoped<CheckNikUseCase>();
        services.AddScoped<LogoutUseCase>();
        services.AddScoped<RefreshTokenUseCase>();
        
        // Employee
        services.AddScoped<GetEmployeeProfileUseCase>();
        services.AddScoped<GetPayslipsUseCase>();
        services.AddScoped<GetLeaveBalanceUseCase>();
        services.AddScoped<UpdateProfileUseCase>();
        
        // HSE
        services.AddScoped<SubmitHazardReportUseCase>();
        services.AddScoped<SubmitSafetyBriefingUseCase>();

        // Operations
        services.AddScoped<ClaimMealVoucherUseCase>();
        services.AddScoped<SubmitSuggestionUseCase>();
        
        return services;
    }
}
