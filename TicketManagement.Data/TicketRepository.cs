using Microsoft.EntityFrameworkCore;
using TicketManagement.Data.Interfaces;

namespace TicketManagement.Data;

public class TicketRepository : ITicketRepository
{
    private readonly TicketDbContext ticketDbContext;

    public TicketRepository(TicketDbContext ticketDbContext)
    {
        this.ticketDbContext = ticketDbContext;
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        ticket.Status = "Open";
        ticket.CreatedDate = DateTime.UtcNow;

        ticketDbContext.Tickets.Add(ticket);

        await ticketDbContext.SaveChangesAsync();

        return ticket;
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await ticketDbContext.Tickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id);
    }

    public async Task<Ticket?> UpdateTicketAsync(int id, Ticket updatedTicket)
    {
        Ticket? existingTicket = await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.Title = updatedTicket.Title;
        existingTicket.Description = updatedTicket.Description;

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> AssignTicketAsync(int id, string assignedTo)
    {
        Ticket? existingTicket = await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.AssignedTo = assignedTo;
        existingTicket.Status = "Assigned";

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> CloseTicketAsync(int id)
    {
        Ticket? existingTicket = await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.Status = "Closed";

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }
}