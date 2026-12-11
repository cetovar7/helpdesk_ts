using Helpdesk.Application.DTO.Request;
using Helpdesk.Application.DTO.Response;

namespace Helpdesk.Application.Interfaz.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
