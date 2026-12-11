using Helpdesk.Application.DTO;
using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.Interfaz.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Helpdesk.Api.Controllers
{
    [Route("api/tickets/{ticketId:int}/comments")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class TicketCommentsController : ControllerBase
    {
        private readonly ICommentService _comments;

        public TicketCommentsController(ICommentService comments)
        {
            _comments = comments;
        }

        /// <summary>Lista los comentarios de un ticket, del más antiguo al más reciente.</summary>
        /// <response code="200">Comentarios del ticket.</response>
        /// <response code="404">El ticket no existe.</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<CommentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CommentDto>>> GetAll(int ticketId)
        {
            return Ok(await _comments.GetByTicketAsync(ticketId));
        }

        /// <summary>Agrega un comentario a un ticket. Su autor es el usuario del token.</summary>
        /// <response code="201">Comentario creado.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="404">El ticket no existe.</response>
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CommentDto>> Add(int ticketId, CreateCommentRequest request)
        {
            var comment = await _comments.AddAsync(ticketId, request);
            return CreatedAtAction(nameof(GetAll), new { ticketId }, comment);
        }
    }
}
