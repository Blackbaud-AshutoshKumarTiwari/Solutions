using Microsoft.EntityFrameworkCore;
using TicketManagement.Data.Interfaces;

namespace TicketManagement.Data;

public class TicketRepository : ITicketRepository
{
    private readonly TicketDbContext ticketDbContext;

    public TicketRepository(
        TicketDbContext ticketDbContext)
    {
        this.ticketDbContext = ticketDbContext;
    }

    public async Task<Ticket> CreateTicketAsync(
        Ticket ticket)
    {
        ticketDbContext.Tickets.Add(ticket);

        await ticketDbContext.SaveChangesAsync();

        return ticket;
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await ticketDbContext.Tickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id);
    }

    public async Task<Ticket?> UpdateTicketAsync(
        int id,
        Ticket updatedTicket)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.Title = updatedTicket.Title;
        existingTicket.Description = updatedTicket.Description;

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> AssignTicketAsync(
        int id,
        string assignedTo)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.AssignedTo = assignedTo;

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> CloseTicketAsync(int id)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }
    public async Task<List<Ticket>> GetTicketsAsync(
    string? status,
    string? sortBy,
    int pageNumber,
    int pageSize)
    {
        IQueryable<Ticket> query =
            ticketDbContext.Tickets;

        // Filtering
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(
                ticket => ticket.Status == status);
        }

        // Sorting
        query = sortBy switch
        {
            "Title" =>
                query.OrderBy(ticket => ticket.Title),

            "Status" =>
                query.OrderBy(ticket => ticket.Status),

            _ =>
                query.OrderBy(ticket => ticket.CreatedDate)
        };

        // Pagination
        query = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return await query.ToListAsync();
    }
}