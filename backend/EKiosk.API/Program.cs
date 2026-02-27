using EKiosk.API.Extensions;
using EKiosk.Application.Extensions;
using EKiosk.Infrastructure.Extensions;
using EKiosk.Infrastructure.Persistence;
using Serilog;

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
    .AddDbContextCheck<EKioskDbContext>();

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
app.UseHttpsRedirection();
app.UseCors("DefaultPolicy");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

try
{
    Log.Information("Starting EKiosk API...");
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
