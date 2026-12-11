using System.ComponentModel.DataAnnotations;
using Helpdesk.Domain.Rules;

namespace Helpdesk.Application.DTO.Request;

/// <summary>Credenciales para iniciar sesión.</summary>
public class LoginRequest
{
    /// <summary>Email del usuario.</summary>
    /// <example>operador@helpdesk.com</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EmailAddress(ErrorMessage = "El campo {0} debe ser un email válido.")]
    [StringLength(TicketRules.UserMaxLength, ErrorMessage = "El campo {0} debe tener como máximo {1} caracteres.")]
    public string Email { get; init; } = string.Empty;

    /// <summary>Contraseña del usuario.</summary>
    /// <example>demo1</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(100, ErrorMessage = "El campo {0} debe tener como máximo {1} caracteres.")]
    public string Password { get; init; } = string.Empty;
}
