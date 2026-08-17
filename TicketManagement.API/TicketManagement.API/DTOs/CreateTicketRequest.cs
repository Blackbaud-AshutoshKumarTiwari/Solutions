namespace TicketManagement.API.DTOs;

public class CreateTicketRequest : TicketRequestBase
{
    public string? Priority { get; set; }

    public int? CategoryId { get; set; }

    public string? CreatedBy { get; set; }
}