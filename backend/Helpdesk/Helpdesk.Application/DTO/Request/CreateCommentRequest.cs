using System.ComponentModel.DataAnnotations;
using Helpdesk.Domain.Rules;

namespace Helpdesk.Application.DTO.Request;

/// <summary>Datos para agregar un comentario.</summary>
public class CreateCommentRequest
{
    /// <summary>Texto del comentario (2 a 1000 caracteres).</summary>
    /// <example>Reinicié el cliente VPN y el problema continúa.</example>
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(TicketRules.CommentMaxLength, MinimumLength = TicketRules.CommentMinLength, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
    public string Text { get; init; } = string.Empty;
}
