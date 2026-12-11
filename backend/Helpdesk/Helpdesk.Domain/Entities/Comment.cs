using Helpdesk.Domain.Rules;
using Helpdesk.Utilities;

namespace Helpdesk.Domain.Entities;

public class Comment
{
    private Comment()
    {
        Text = string.Empty;
        CreatedBy = string.Empty;
    }

    public int Id { get; private set; }

    public int TicketId { get; private set; }

    public string Text { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public string CreatedBy { get; private set; }

    public static Comment Create(int ticketId, string text, string createdBy, DateTime now)
    {
        return new Comment
        {
            TicketId = ticketId,
            Text = Util.Text(text, nameof(Text), TicketRules.CommentMinLength, TicketRules.CommentMaxLength),
            CreatedBy = Util.Text(createdBy, nameof(CreatedBy), 1, TicketRules.UserMaxLength),
            CreatedAt = now
        };
    }
}
