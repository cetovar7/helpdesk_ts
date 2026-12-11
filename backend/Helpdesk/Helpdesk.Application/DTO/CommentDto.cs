namespace Helpdesk.Application.DTO;

/// <summary>Comentario expuesto por la API.</summary>
public record CommentDto(int Id, int TicketId, string Text, DateTime CreatedAt, string CreatedBy);
