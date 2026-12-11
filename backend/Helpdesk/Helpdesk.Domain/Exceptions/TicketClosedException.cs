namespace Helpdesk.Domain.Exceptions;

/// <summary>Se intentó modificar un ticket cerrado. Se traduce a 409.</summary>
public class TicketClosedException : DomainException
{
    public TicketClosedException() : base("El ticket está cerrado y no se puede modificar.") { }
}
