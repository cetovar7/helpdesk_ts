using System.ComponentModel.DataAnnotations;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.DTO.Request;

/// <summary>Nuevo estado del ticket. Debe ser el siguiente en el flujo.</summary>
public class ChangeTicketStatusRequest
{
    /// <summary>Estado destino: InProgress, Resolved o Closed.</summary>
    /// <example>InProgress</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EnumDataType(typeof(TicketStatusEnum), ErrorMessage = "El valor de {0} no es válido.")]
    public TicketStatusEnum? Status { get; init; }
}
