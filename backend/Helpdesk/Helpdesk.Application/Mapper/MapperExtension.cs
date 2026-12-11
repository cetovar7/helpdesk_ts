using Helpdesk.Application.DTO;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Mapper
{
    public static class MapperExtension
    {

        public static TicketDto ToDto(this Ticket ticket)
        {
            return new TicketDto(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Priority,
            ticket.Status,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.CreatedBy
            );
        }

        public static CommentDto ToDto(this Comment comment)
        {
            return new CommentDto(
            comment.Id,
            comment.TicketId,
            comment.Text,
            comment.CreatedAt,
            comment.CreatedBy
            );
        }
    }

}
