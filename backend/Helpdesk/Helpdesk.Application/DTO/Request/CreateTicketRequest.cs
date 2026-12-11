using System.ComponentModel.DataAnnotations;
using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Rules;

namespace Helpdesk.Application.DTO.Request;

/// <summary>Datos para crear un ticket. Solo incluye los campos que el cliente puede definir.</summary>
public class CreateTicketRequest
{
    /// <summary>Título del ticket (5 a 120 caracteres).</summary>
    /// <example>No funciona la VPN</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(TicketRules.TitleMaxLength, MinimumLength = TicketRules.TitleMinLength, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
    public string Title { get; init; } = string.Empty;

    /// <summary>Descripción del problema (10 a 2000 caracteres).</summary>
    /// <example>Desde esta mañana la VPN corporativa rechaza mis credenciales.</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(TicketRules.DescriptionMaxLength, MinimumLength = TicketRules.DescriptionMinLength, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
    public string Description { get; init; } = string.Empty;

    /// <summary>Prioridad: Low, Medium, High o Critical.</summary>
    /// <example>High</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EnumDataType(typeof(TicketPriorityEnum), ErrorMessage = "El valor de {0} no es válido.")]
    public TicketPriorityEnum? Priority { get; init; }
}
