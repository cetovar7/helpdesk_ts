using Helpdesk.Domain.Enums;

namespace Helpdesk.Domain.Rules;

/// <summary>Define el flujo de estados permitido: Open, InProgress, Resolved, Closed.</summary>
public static class TicketStatusFlow
{

    public static bool CanTransition(TicketStatusEnum from, TicketStatusEnum to)
    {
        return Next(from) == to;
    }

    public static TicketStatusEnum? Next(TicketStatusEnum current)
    {
        switch (current)
        {
            case TicketStatusEnum.Open:
                return TicketStatusEnum.InProgress;

            case TicketStatusEnum.InProgress:
                return TicketStatusEnum.Resolved;

            case TicketStatusEnum.Resolved:
                return TicketStatusEnum.Closed;

            default:
                return null;
        }
    }


}
