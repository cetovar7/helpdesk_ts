using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Helpdesk.Application.DTO.Response;
using Helpdesk.Application.Interfaz.Services;
using Helpdesk.Application.Settings;
using Helpdesk.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Helpdesk.Application.Services;

/// <summary>Emite tokens JWT firmados con HMAC-SHA256.</summary>
public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;
    private readonly TimeProvider _timeProvider;

    public JwtService(JwtSettings settings, TimeProvider timeProvider)
    {
        _settings = settings;
        _timeProvider = timeProvider;
    }

    public AccessToken Generate(User user)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_settings.ExpireMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Email),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("role", user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
