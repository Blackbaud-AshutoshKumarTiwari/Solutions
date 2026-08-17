using TicketManagement.Business.Constants;
using TicketManagement.Business.Interfaces;
using TicketManagement.Data;
using TicketManagement.Data.Interfaces;

namespace TicketManagement.Business;

public class TicketService : ITicketService
{
    private readonly ITicketRepository ticketRepository;

    public TicketService(
        ITicketRepository ticketRepository)
    {
        this.ticketRepository = ticketRepository;
    }

    public async Task<Ticket> CreateTicketAsync(
        Ticket ticket)
    {
        ticket.Status = TicketStatus.Open;
        ticket.CreatedDate = DateTime.UtcNow;

        return await ticketRepository
            .CreateTicketAsync(ticket);
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await ticketRepository
            .GetTicketByIdAsync(id);
    }

    public async Task<Ticket?> UpdateTicketAsync(
        int id,
        Ticket ticket)
    {
        return await ticketRepository
            .UpdateTicketAsync(id, ticket);
    }

    public async Task<Ticket?> AssignTicketAsync(
        int id,
        string assignedTo)
    {
        Ticket? ticket =
            await ticketRepository.GetTicketByIdAsync(id);

        if (ticket == null)
        {
            return null;
        }

        if (ticket.Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Cannot assign a closed ticket.");
        }

        ticket.Status = TicketStatus.Assigned;

        return await ticketRepository
            .AssignTicketAsync(id, assignedTo);
    }

    public async Task<Ticket?> CloseTicketAsync(int id)
    {
        Ticket? ticket =
            await ticketRepository.GetTicketByIdAsync(id);

        if (ticket == null)
        {
            return null;
        }


        if (ticket.Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException(
                "Ticket is already closed.");
        }

        ticket.Status = TicketStatus.Closed;

        return await ticketRepository
            .CloseTicketAsync(id);
    }
    public async Task<List<Ticket>> GetTicketsAsync(
    string? status,
    string? sortBy,
    int pageNumber,
    int pageSize)
    {
        return await ticketRepository
            .GetTicketsAsync(
                status,
                sortBy,
                pageNumber,
                pageSize);
    }

    public async Task<List<Ticket>> SearchTicketsAsync(
        string? status,
        string? priority,
        int? categoryId,
        string? assignedTo)
    {
        return await ticketRepository
            .SearchTicketsAsync(status, priority, categoryId, assignedTo);
    }

    public async Task<Ticket?> CreateTicketUsingSPAsync(Ticket ticket)
    {
        return await ticketRepository.CreateTicketUsingSPAsync(ticket);
    }

    public async Task<List<Ticket>> SearchTicketsUsingSPAsync(
        string? status,
        string? priority,
        int? categoryId)
    {
        return await ticketRepository.SearchTicketsUsingSPAsync(
            status,
            priority,
            categoryId);
    }
}