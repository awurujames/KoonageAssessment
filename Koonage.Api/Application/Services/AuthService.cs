using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Koonage.Api.Application.Dtos;
using Koonage.Api.Application.Authentication;
using Koonage.Api.Domain.Entities;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Koonage.Api.Application.Services;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    IOptions<JwtOptions> jwtOptions)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == email, cancellationToken))
            throw new InvalidOperationException("An account with this email already exists.");

        var user = new User { FullName = request.FullName.Trim(), Email = email, Role = UserRoles.Customer };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password.");

        return CreateResponse(user);
    }

    public async Task<AuthResponse> CreateSupportAdminAsync(CreateSupportAdminRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == email, cancellationToken))
            throw new InvalidOperationException("An account with this email already exists.");
        var user = new User { FullName = request.FullName.Trim(), Email = email, Role = UserRoles.SupportAdmin };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        var options = jwtOptions.Value;
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)), SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var token = new JwtSecurityToken(options.Issuer, options.Audience, claims, expires: DateTime.UtcNow.AddMinutes(options.Minutes), signingCredentials: credentials);
        return new AuthResponse(user.Id, user.Email, user.Role, new JwtSecurityTokenHandler().WriteToken(token));
    }
}
