using TicketManagement.Data;

namespace TicketManagement.Business.Interfaces;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(Ticket ticket);

    Task<Ticket?> GetTicketByIdAsync(int id);

    Task<Ticket?> UpdateTicketAsync(int id, Ticket ticket);

    Task<Ticket?> AssignTicketAsync(int id, string assignedTo);

    Task<Ticket?> CloseTicketAsync(int id);

    Task<Ticket?> CreateTicketUsingSPAsync(Ticket ticket);

    Task<List<Ticket>> SearchTicketsUsingSPAsync(
        string? status,
        string? priority,
        int? categoryId);

    Task<List<Ticket>> GetTicketsAsync(
        string? status,
        string? sortBy,
        int pageNumber,
        int pageSize);

    Task<List<Ticket>> SearchTicketsAsync(
        string? status,
        string? priority,
        int? categoryId,
        string? assignedTo);
}