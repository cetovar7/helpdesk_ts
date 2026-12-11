using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Common;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Tickets;

namespace Helpdesk.Application.Interfaz.Services
{
    public interface ITicketService
    {
        Task<TicketDto> CreateAsync(CreateTicketRequest request);
        Task<TicketDto> GetByIdAsync(int id);

        Task<TicketDto> UpdateAsync(int id, UpdateTicketRequest request);
        Task<PagedResult<TicketDto>> SearchAsync(TicketQueryParameters query, CancellationToken cancellationToken = default);

        Task<TicketDto> ChangeStatusAsync(int id, ChangeTicketStatusRequest request);

    }
}
