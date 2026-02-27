using EKiosk.Domain.Entities;

namespace EKiosk.Application.Interfaces;

public interface IIdentityService
{
    string HashPin(string pin, string salt);
    bool VerifyPin(string pin, string salt, string hash);
    string GenerateToken(Employee employee);
    string GenerateSalt();
    System.Security.Claims.ClaimsPrincipal? GetPrincipalFromToken(string token);
}
