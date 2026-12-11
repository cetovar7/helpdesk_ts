using Helpdesk.Domain.Enums;

namespace Helpdesk.Domain.Exceptions;

/// <summary>El cambio de estado no respeta el flujo permitido. Se traduce a 409.</summary>
public class InvalidStatusTransitionException : DomainException
{
    public InvalidStatusTransitionException(TicketStatusEnum from, TicketStatusEnum to) : base($"No se puede cambiar el estado de '{from}' a '{to}'.") { From = from; To = to; }

    public TicketStatusEnum From { get; }

    public TicketStatusEnum To { get; }
}
