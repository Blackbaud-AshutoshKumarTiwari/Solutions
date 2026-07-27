using System.Collections.Generic;
using System.Net.Sockets;
using TicketManagement.Data;

namespace TicketManagement.Business;

public class TicketService
{
    private readonly TicketRepository ticketRepository = new();

    public void CreateTicket(int id, string title, string description)
    {
        Ticket ticket = new()
        {
            Id = id,
            Title = title,
            Description = description,
            Status = "Open"
        };

        ticketRepository.AddTicket(ticket);
    }

    public List<Ticket> GetAllTickets()
    {
        return ticketRepository.GetAllTickets();
    }

    public Ticket? GetTicketById(int id)
    {
        return ticketRepository.GetTicketById(id);
    }
}