using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Domain.Entities;
using Helpdesk.Infrastructure.Percistencia;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HelpdeskDbContext _db;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public UserRepository(HelpdeskDbContext db)
        {
            _db = db;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLower();
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        }

        public string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool Verify(string passwordHash, string password)
        {
            var result = _hasher.VerifyHashedPassword(null!, passwordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
