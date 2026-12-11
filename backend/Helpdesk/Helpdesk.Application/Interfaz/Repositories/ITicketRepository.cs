using Helpdesk.Application.DTO.Tickets;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaz.Repositories
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<List<Ticket>> SearchAsync(TicketQueryParameters query, CancellationToken cancellationToken = default);

        Task<int> CountAsync(TicketQueryParameters query, CancellationToken cancellationToken = default);

        Task AddAsync(Ticket ticket);

        Task UpdateAsync(Ticket ticket);

    }
}
