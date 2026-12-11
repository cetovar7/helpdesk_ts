using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaz.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        string Hash(string password);

        bool Verify(string passwordHash, string password);
    }
}
