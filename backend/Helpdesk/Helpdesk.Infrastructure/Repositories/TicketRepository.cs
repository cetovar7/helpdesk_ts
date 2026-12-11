using Helpdesk.Application.DTO.Common;
using Helpdesk.Application.DTO.Tickets;
using Helpdesk.Application.Interfaz.Repositories;
using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;
using Helpdesk.Infrastructure.Percistencia;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly HelpdeskDbContext _db;

    public TicketRepository(HelpdeskDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Ticket ticket)
    {
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();
    }

    public async Task<int> CountAsync(TicketQueryParameters query, CancellationToken cancellationToken = default)
    {
        var tickets = ApplyFilters(query);
        return await tickets.CountAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var ticket = await _db.Tickets.AnyAsync(t => t.Id == id);
        return ticket;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Ticket>> SearchAsync(TicketQueryParameters query, CancellationToken cancellationToken = default)
    {
        var tickets = ApplyFilters(query);
        tickets = ApplySort(tickets, query.SortBy, query.SortDir);

        var skip = (query.Page - 1) * query.PageSize;

        return await tickets
            .Skip(skip)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _db.Tickets.Update(ticket);
        await _db.SaveChangesAsync();
    }

    private IQueryable<Ticket> ApplyFilters(TicketQueryParameters query)
    {
        IQueryable<Ticket> tickets = _db.Tickets.AsNoTracking();

        if (query.Status != null)
        {
            var status = query.Status.Value;
            tickets = tickets.Where(t => t.Status == status);
        }

        if (query.Priority != null)
        {
            var priority = query.Priority.Value;
            tickets = tickets.Where(t => t.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var text = query.Q.Trim().ToLower();
            tickets = tickets.Where(t => t.Title.ToLower().Contains(text) || t.Description.ToLower().Contains(text));
        }

        return tickets;
    }

    private static IQueryable<Ticket> ApplySort(IQueryable<Ticket> tickets, TicketSortFieldEnum sortBy, SortDirection sortDir)
    {
        if (sortDir == SortDirection.Asc)
        {
            if (sortBy == TicketSortFieldEnum.Title)
            {
                return tickets.OrderBy(t => t.Title).ThenBy(t => t.Id);
            }

            if (sortBy == TicketSortFieldEnum.Priority)
            {
                return tickets.OrderBy(t => t.Priority).ThenBy(t => t.Id);
            }

            if (sortBy == TicketSortFieldEnum.Status)
            {
                return tickets.OrderBy(t => t.Status).ThenBy(t => t.Id);
            }

            return tickets.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id);
        }

        if (sortBy == TicketSortFieldEnum.Title)
        {
            return tickets.OrderByDescending(t => t.Title).ThenByDescending(t => t.Id);
        }

        if (sortBy == TicketSortFieldEnum.Priority)
        {
            return tickets.OrderByDescending(t => t.Priority).ThenByDescending(t => t.Id);
        }

        if (sortBy == TicketSortFieldEnum.Status)
        {
            return tickets.OrderByDescending(t => t.Status).ThenByDescending(t => t.Id);
        }

        return tickets.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
    }


}
