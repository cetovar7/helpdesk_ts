using AutoMapper;
using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.Exceptions;
using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Application.Interfaz.Services;
using Helpdesk.Domain.Entities;
using Helpdesk.Utilities;
using Microsoft.Extensions.Logging;

namespace Helpdesk.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ITicketRepository _tickets;
        private readonly ICommentRepository _comments;
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<CommentService> _logger;

        public CommentService(ITicketRepository tickets, ICommentRepository comments, IMapper mapper, ICurrentUser currentUser, ILogger<CommentService> logger)
        {
            _tickets = tickets;
            _comments = comments;
            _mapper = mapper;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<CommentDto> AddAsync(int ticketId, CreateCommentRequest request)
        {
            var user = _currentUser.UserId;
            if (user == null)
            {
                throw new UnauthenticatedException();
            }

            await EnsureTicketExistsAsync(ticketId);

            var comment = Comment.Create(ticketId, request.Text, user, Util.Now());

            await _comments.AddAsync(comment);

            _logger.LogInformation("Comentario {CommentId} agregado al ticket {TicketId} por {User}", comment.Id, ticketId, user);

            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<List<CommentDto>> GetByTicketAsync(int ticketId)
        {
            await EnsureTicketExistsAsync(ticketId);

            var comments = await _comments.GetByTicketIdAsync(ticketId);
            return _mapper.Map<List<CommentDto>>(comments);
        }

        private async Task EnsureTicketExistsAsync(int ticketId)
        {
            if (!await _tickets.ExistsAsync(ticketId))
            {
                throw new NotFoundException("Ticket", ticketId);
            }
        }
    }
}
