using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaz.Services
{
    public interface ICommentService
    {
        Task<List<CommentDto>> GetByTicketAsync(int ticketId);

        Task<CommentDto> AddAsync(int ticketId, CreateCommentRequest request);

    }
}
