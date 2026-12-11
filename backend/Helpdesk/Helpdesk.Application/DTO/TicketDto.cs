using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.DTO;

/// <summary>Ticket expuesto por la API.</summary>
public  record TicketDto(
    int Id,
    string Title,
    string Description,
    TicketPriorityEnum Priority,
    TicketStatusEnum Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string CreatedBy);
