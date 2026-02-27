using EKiosk.API.Extensions;
using EKiosk.API.Middleware;
using EKiosk.Application.Extensions;
using EKiosk.Infrastructure.Extensions;
using EKiosk.Infrastructure.Persistence;
using Serilog;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Observability (Serilog) ---
builder.AddObservability();

// --- 2. API Infrastructure (CORS, Rate Limiting, Cache, Versioning) ---
builder.Services.AddApiInfrastructure();

// --- 3. Authentication & Authorization ---
builder.Services.AddAuthConfiguration(builder.Configuration);

// --- 4. Persistence, Resilience, Validation ---
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructureResilience();
builder.Services.AddInfrastructureValidation();
builder.Services.AddInfrastructureServices();
builder.Services.AddApplicationUseCases();

// --- 5. Health Checks ---
builder.Services.AddHealthChecks()
    .AddDbContextCheck<EKioskDbContext>(tags: new[] { "ready", "db" });

// --- 6. Security Documentation (Swagger) ---
builder.Services.AddSecurityDocumentation();

builder.Services.AddControllers();

var app = builder.Build();

// --- HTTP Request Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpMetrics();

app.UseRouting();
app.UseCors("DefaultPolicy");
app.UseHttpsRedirection();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// --- Health Check Details ---
app.MapHealthChecks("/health/details", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            duration = report.TotalDuration,
            details = report.Entries.Select(e => new
            {
                key = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        });
        await context.Response.WriteAsync(result);
    }
});

app.MapControllers();

try
{
    Log.Information("Starting EKiosk API...");
app.MapMetrics();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
