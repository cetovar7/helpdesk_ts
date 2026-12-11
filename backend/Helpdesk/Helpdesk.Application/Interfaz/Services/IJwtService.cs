using Helpdesk.Application.DTO.Response;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaz.Services
{
    public interface IJwtService
    {
        AccessToken Generate(User user);
    }
}
