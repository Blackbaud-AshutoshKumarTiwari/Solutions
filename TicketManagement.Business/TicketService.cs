using TicketManagement.Business.Interfaces;
using TicketManagement.Data;
using TicketManagement.Data.Interfaces;

namespace TicketManagement.Business;

public class TicketService : ITicketService
{
    private readonly ITicketRepository ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        this.ticketRepository = ticketRepository;
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        return await ticketRepository.CreateTicketAsync(ticket);
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await ticketRepository.GetTicketByIdAsync(id);
    }

    public async Task<Ticket?> UpdateTicketAsync(int id, Ticket ticket)
    {
        return await ticketRepository.UpdateTicketAsync(id, ticket);
    }

    public async Task<Ticket?> AssignTicketAsync(int id, string assignedTo)
    {
        return await ticketRepository.AssignTicketAsync(id, assignedTo);
    }

    public async Task<Ticket?> CloseTicketAsync(int id)
    {
        return await ticketRepository.CloseTicketAsync(id);
    }
}