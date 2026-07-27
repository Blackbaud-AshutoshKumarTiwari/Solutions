namespace TicketManagement.Data;

public class TicketRepository
{
    private readonly List<Ticket> tickets = new();

    public void AddTicket(Ticket ticket)
    {
        tickets.Add(ticket);
    }

    public List<Ticket> GetAllTickets()
    {
        return tickets;
    }

    public Ticket? GetTicketById(int id)
    {
        return tickets.FirstOrDefault(ticket => ticket.Id == id);
    }
}