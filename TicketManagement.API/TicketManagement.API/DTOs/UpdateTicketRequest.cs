namespace TicketManagement.API.DTOs;

public class UpdateTicketRequest : TicketRequestBase
{
    public string? Priority { get; set; }

    public int? CategoryId { get; set; }
}