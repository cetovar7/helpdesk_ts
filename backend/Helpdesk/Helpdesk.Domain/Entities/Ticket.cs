using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Exceptions;
using Helpdesk.Domain.Rules;
using Helpdesk.Utilities;

namespace Helpdesk.Domain.Entities;

public class Ticket
{
    private readonly List<Comment> _comments = [];

    private Ticket()
    {
        Title = string.Empty;
        Description = string.Empty;
        CreatedBy = string.Empty;
    }

    public int Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public TicketPriorityEnum Priority { get; private set; }

    public TicketStatusEnum Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public string CreatedBy { get; private set; }

    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    public static Ticket Create(string title, string description, TicketPriorityEnum priority, string createdBy, DateTime now)
    {
        return new Ticket
        {
            Title = Util.Text(title, nameof(Title), TicketRules.TitleMinLength, TicketRules.TitleMaxLength),
            Description = Util.Text(description, nameof(Description), TicketRules.DescriptionMinLength, TicketRules.DescriptionMaxLength),
            Priority = Util.DefinedEnum(priority, nameof(Priority)),
            Status = TicketStatusEnum.Open,
            CreatedBy = Util.Text(createdBy, nameof(CreatedBy), 1, TicketRules.UserMaxLength),
            CreatedAt = now
        };
    }

    public void Update(string title, string description, TicketPriorityEnum priority, DateTime now)
    {
        EnsureNotClosed();

        Title = Util.Text(title, nameof(Title), TicketRules.TitleMinLength, TicketRules.TitleMaxLength);
        Description = Util.Text(description, nameof(Description), TicketRules.DescriptionMinLength, TicketRules.DescriptionMaxLength);
        Priority = Util.DefinedEnum(priority, nameof(Priority));
        UpdatedAt = now;
    }

    public void ChangeStatus(TicketStatusEnum newStatus, DateTime now)
    {
        Util.DefinedEnum(newStatus, nameof(Status));

        if (!TicketStatusFlow.CanTransition(Status, newStatus))
        {
            throw new InvalidStatusTransitionException(Status, newStatus);
        }

        Status = newStatus;
        UpdatedAt = now;
    }

    private void EnsureNotClosed()
    {
        if (Status == TicketStatusEnum.Closed)
        {
            throw new TicketClosedException();
        }
    }
}
