using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaz.Repositories
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetByTicketIdAsync(int ticketId);

        Task AddAsync(Comment comment);
    }
}
