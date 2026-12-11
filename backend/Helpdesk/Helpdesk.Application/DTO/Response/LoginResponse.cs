using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.DTO.Response;

/// <summary>Resultado de un login correcto.</summary>
public class LoginResponse
{
    public string Token { get; init; } = string.Empty;

    public DateTime ExpiresAt { get; init; }

    public string Email { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public UserRoleEnum Role { get; init; }
}
