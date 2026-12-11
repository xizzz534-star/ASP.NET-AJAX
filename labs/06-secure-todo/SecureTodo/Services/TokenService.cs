using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecureTodo.Data;
using SecureTodo.Models;

namespace SecureTodo.Services;

public class TokenService
{
    private readonly JwtSettings _jwt;
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public TokenService(IOptions<JwtSettings> jwt, AppDbContext db, UserManager<AppUser> userManager)
    {
        _jwt = jwt.Value;
        _db = db;
        _userManager = userManager;
    }

    /// <summary>Выпускает пару: access (JWT) + refresh (GUID, хранится в БД).</summary>
    public async Task<AuthResponse> IssueTokensAsync(AppUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var now = DateTime.UtcNow;
        var accessExpires = now.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim("role", r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: now,
            expires: accessExpires,
            signingCredentials: creds);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        var refresh = new RefreshToken
        {
            Token = Guid.NewGuid().ToString("N"),
            UserId = user.Id,
            CreatedAt = now,
            ExpiresAt = now.AddDays(_jwt.RefreshTokenDays)
        };
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshToken = refresh.Token,
            RefreshTokenExpiresAt = refresh.ExpiresAt,
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }

    /// <summary>Ротация: старый refresh отзывается, выдаётся новая пара. null => 401.</summary>
    public async Task<AuthResponse?> RefreshAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (stored == null || !stored.IsActive)
            return null;

        var user = await _userManager.FindByIdAsync(stored.UserId);
        if (user == null || await _userManager.IsLockedOutAsync(user))
            return null;

        stored.RevokedAt = DateTime.UtcNow;

        var response = await IssueTokensAsync(user); // сохраняет и RevokedAt, и новый токен
        stored.ReplacedByToken = response.RefreshToken;
        await _db.SaveChangesAsync();

        return response;
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (stored != null && stored.RevokedAt == null)
        {
            stored.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task RevokeAllAsync(string userId)
    {
        var tokens = await _db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();

        foreach (var t in tokens)
            t.RevokedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }
}
