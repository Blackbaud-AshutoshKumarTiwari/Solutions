namespace TicketManagement.Data.Interfaces;

public interface ITicketRepository
{
    Task<Ticket> CreateTicketAsync(Ticket ticket);

    Task<Ticket?> GetTicketByIdAsync(int id);

    Task<Ticket?> UpdateTicketAsync(int id, Ticket ticket);

    Task<Ticket?> AssignTicketAsync(int id, string assignedTo);

    Task<Ticket?> CloseTicketAsync(int id);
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

    Task<List<Ticket>> SearchTicketsUsingSPAsync(
        string? status,
        string? priority,
        int? categoryId);

    Task<Ticket?> CreateTicketUsingSPAsync(Ticket ticket);
}