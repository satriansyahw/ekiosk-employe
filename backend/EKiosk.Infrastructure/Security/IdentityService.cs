using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;
using Microsoft.Extensions.Logging;
using Prometheus;
using BC = BCrypt.Net.BCrypt;

namespace EKiosk.Infrastructure.Security;

public class IdentityService : IIdentityService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<IdentityService> _logger;
    private static readonly Counter AuthAttemptsCounter = Metrics.CreateCounter("ekiosk_auth_attempts_total", "Total number of authentication attempts");
    private static readonly Counter AuthFailuresCounter = Metrics.CreateCounter("ekiosk_auth_failures_total", "Total number of authentication failures");

    public IdentityService(IConfiguration configuration, ILogger<IdentityService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public string GenerateSalt() => BC.GenerateSalt();

    public string HashPin(string pin, string salt) => BC.HashPassword(pin + salt);

    public bool VerifyPin(string pin, string salt, string hash)
    {
        _logger.LogInformation("Verifying PIN: Length={PinLength}, Salt='{Salt}', Hash='{Hash}'", pin.Length, salt, hash);
        AuthAttemptsCounter.Inc();
        try
        {
            var input = pin + salt;
            var isValid = BCrypt.Net.BCrypt.Verify(input, hash);
            if (!isValid)
            {
                AuthFailuresCounter.Inc();
            }
            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in VerifyPin. HashLength={HashLength}", hash?.Length ?? 0);
            throw;
        }
    }

    public string GenerateToken(Employee employee)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, employee.Id.ToString()),
            new("nik", employee.Nik),
            new(ClaimTypes.Name, employee.FullName),
            new("position", employee.Position ?? ""),
            new("dept", employee.Department?.DeptName ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(double.Parse(jwtSettings["DurationInMinutes"] ?? "60")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? GetPrincipalFromToken(string token)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!)),
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                return null;

            return principal;
        }
        catch
        {
            return null;
        }
    }
}
