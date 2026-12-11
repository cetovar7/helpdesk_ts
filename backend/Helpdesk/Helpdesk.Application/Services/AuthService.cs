using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Response;
using Helpdesk.Application.Exceptions;
using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Application.Interfaz.Services;
using Helpdesk.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Helpdesk.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly ILogger<AuthService> _logger;
    private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

    public AuthService(IUserRepository users, IJwtService jwt, ILogger<AuthService> logger)
    {
        _users = users;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var user = await _users.GetByEmailAsync(email);

        if (user == null || !_users.Verify(user.PasswordHash, request.Password))
        {
            _logger.LogWarning("Intento de login fallido para {Email}", email);
            throw new UnauthenticatedException("El email o la contraseña no son correctos.");
        }

        _logger.LogInformation("Login correcto de {Email} con rol {Role}", user.Email, user.Role);

        var token = _jwt.Generate(user);

        return new LoginResponse
        {
            Token = token.Value,
            ExpiresAt = token.ExpiresAt,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = user.Role
        };
    }

    public string Hash(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verify(string passwordHash, string password)
    {
        var result = _hasher.VerifyHashedPassword(null!, passwordHash, password);
        return result != PasswordVerificationResult.Failed;
    }


}
