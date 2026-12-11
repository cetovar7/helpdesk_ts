namespace Helpdesk.Domain.Enums;

/// <summary>Estado del ticket. El flujo es lineal: Open, InProgress, Resolved, Closed.</summary>
public enum TicketStatusEnum
{
    Open = 1,
    InProgress = 2,
    Resolved = 3,
    Closed = 4
}
