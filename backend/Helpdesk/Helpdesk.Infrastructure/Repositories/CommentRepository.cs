using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Domain.Entities;
using Helpdesk.Infrastructure.Percistencia;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly HelpdeskDbContext _db;

    public CommentRepository(HelpdeskDbContext db)
    {
        _db = db;
    }

    public async Task<List<Comment>> GetByTicketIdAsync(int ticketId)
    {
        return await _db.Comments
            .AsNoTracking()
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ToListAsync();
    }

    public async Task AddAsync(Comment comment)
    {
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
    }


}
