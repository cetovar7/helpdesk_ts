using AutoMapper;
using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Common;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Tickets;
using Helpdesk.Application.Exceptions;
using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Application.Interfaz.Services;
using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Exceptions;
using Helpdesk.Utilities;
using Microsoft.Extensions.Logging;

namespace Helpdesk.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _tickets;
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<TicketService> _logger;

        public TicketService(ITicketRepository tickets, IMapper mapper, ICurrentUser currentUser, ILogger<TicketService> logger)
        {
            _tickets = tickets;
            _mapper = mapper;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<TicketDto> CreateAsync(CreateTicketRequest request)
        {
            var ticket = Ticket.Create(request.Title, request.Description, RequirePriority(request.Priority), _currentUser.UserId, Util.Now());

            await _tickets.AddAsync(ticket);

            _logger.LogInformation("Ticket {TicketId} creado por {User} con prioridad {Priority}", ticket.Id, _currentUser.UserId, ticket.Priority);

            return _mapper.Map<TicketDto>(ticket);
        }

        public async Task<TicketDto> GetByIdAsync(int id)
        {
            var ticket = await GetTicketOrThrowAsync(id);
            return _mapper.Map<TicketDto>(ticket);
        }

        public async Task<TicketDto> UpdateAsync(int id, UpdateTicketRequest request)
        {
            var ticket = await GetTicketOrThrowAsync(id);

            ticket.Update(request.Title, request.Description, RequirePriority(request.Priority), Util.Now());
            await _tickets.UpdateAsync(ticket);

            _logger.LogInformation("Ticket {TicketId} actualizado por {User}", ticket.Id, _currentUser.UserId);

            return _mapper.Map<TicketDto>(ticket);
        }


        public async Task<TicketDto> ChangeStatusAsync(int id, ChangeTicketStatusRequest request)
        {
            if (request.Status == null)
                throw new DomainValidationException("Status", "El campo Status es obligatorio.");

            var newStatus = request.Status.Value;

            var ticket = await GetTicketOrThrowAsync(id);
            var previousStatus = ticket.Status;

            ticket.ChangeStatus(newStatus, Util.Now());
            await _tickets.UpdateAsync(ticket);

            _logger.LogInformation("Ticket {TicketId} cambió de {PreviousStatus} a {NewStatus} por {User}", ticket.Id, previousStatus, newStatus, _currentUser.UserId);

            return _mapper.Map<TicketDto>(ticket);
        }

        public async Task<PagedResult<TicketDto>> SearchAsync(TicketQueryParameters query, CancellationToken cancellationToken = default)
        {
            var tickets = await _tickets.SearchAsync(query, cancellationToken);
            var totalCount = await _tickets.CountAsync(query, cancellationToken);

            var items = _mapper.Map<List<TicketDto>>(tickets);

            return new PagedResult<TicketDto>(items, query.Page, query.PageSize, totalCount);
        }

        private static TicketPriorityEnum RequirePriority(TicketPriorityEnum? priority)
        {
            if (priority == null)
                throw new DomainValidationException("Priority", "El campo Priority es obligatorio.");

            return priority.Value;
        }


        private async Task<Ticket> GetTicketOrThrowAsync(int id)
        {
            var ticket = await _tickets.GetByIdAsync(id);

            if (ticket == null)
                throw new NotFoundException("Ticket", id);

            return ticket;
        }


    }
}
