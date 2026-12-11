using System.Security.Claims;
using Helpdesk.Application.Interfaz.Services;


namespace Helpdesk.Api.Authentication;

/// <summary>Obtiene el usuario actual desde los claims de la petición.</summary>
public class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null || httpContext.User.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                return null;
            }

            return httpContext.User.FindFirstValue(ClaimTypes.Email);
        }
    }
}
