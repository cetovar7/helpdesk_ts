using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Response;
using Helpdesk.Application.Interfaz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>Valida email y contraseña y emite un token JWT. Se envía después en el header Authorization: Bearer.</summary>
        /// <response code="200">Credenciales correctas: devuelve el token, su expiración, el email y el rol.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="401">Email o contraseña incorrectos.</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            return Ok(await _auth.LoginAsync(request));
        }
    }
}
