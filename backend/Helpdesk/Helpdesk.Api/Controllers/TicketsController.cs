using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Common;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Tickets;
using Helpdesk.Application.Interfaz.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Helpdesk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _tickets;

        public TicketsController(ITicketService tickets)
        {
            _tickets = tickets;
        }

        /// <summary>Lista tickets con filtros, búsqueda, orden y paginación. Si el cliente cancela la petición, la consulta a la base se cancela.</summary>
        /// <remarks>Ejemplo: GET /api/tickets?status=Open&amp;priority=High&amp;q=vpn&amp;page=1&amp;pageSize=10&amp;sortBy=createdAt&amp;sortDir=desc</remarks>
        /// <response code="200">Página de tickets.</response>
        /// <response code="400">Parámetros de consulta inválidos.</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<TicketDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<TicketDto>>> Search(
            [FromQuery] TicketQueryParameters query,
            CancellationToken cancellationToken)
        {
            return Ok(await _tickets.SearchAsync(query, cancellationToken));
        }

        /// <summary>Obtiene un ticket por su id.</summary>
        /// <response code="200">El ticket.</response>
        /// <response code="404">El ticket no existe.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TicketDto>> GetById(int id)
        {
            return Ok(await _tickets.GetByIdAsync(id));
        }

        /// <summary>Crea un ticket. Queda en estado Open y su creador es el usuario del token.</summary>
        /// <response code="201">Ticket creado.</response>
        /// <response code="400">Datos inválidos.</response>
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TicketDto>> Create(CreateTicketRequest request)
        {
            var ticket = await _tickets.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }

        /// <summary>Actualiza título, descripción y prioridad de un ticket.</summary>
        /// <response code="200">Ticket actualizado.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="404">El ticket no existe.</response>
        /// <response code="409">El ticket está cerrado.</response>
        [HttpPut("{id:int}")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TicketDto>> Update(int id, UpdateTicketRequest request)
        {
            return Ok(await _tickets.UpdateAsync(id, request));
        }

        /// <summary>Cambia el estado de un ticket al siguiente del flujo (Open, InProgress, Resolved, Closed).</summary>
        /// <response code="200">Estado actualizado.</response>
        /// <response code="400">Estado inválido.</response>
        /// <response code="404">El ticket no existe.</response>
        /// <response code="409">La transición no está permitida.</response>
        [HttpPatch("{id:int}/status")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TicketDto>> ChangeStatus(int id, ChangeTicketStatusRequest request)
        {
            return Ok(await _tickets.ChangeStatusAsync(id, request));
        }
    }
}
