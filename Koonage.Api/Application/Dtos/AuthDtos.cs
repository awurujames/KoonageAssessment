namespace Koonage.Api.Application.Dtos;

public sealed record RegisterRequest(string FullName, string Email, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(Guid UserId, string Email, string Role, string Token);
public sealed record CreateSupportAdminRequest(string FullName, string Email, string Password);
