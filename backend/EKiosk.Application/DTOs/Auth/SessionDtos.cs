namespace EKiosk.Application.DTOs.Auth;

public record RefreshRequest(string Token);
public record LogoutRequest(string Token);
