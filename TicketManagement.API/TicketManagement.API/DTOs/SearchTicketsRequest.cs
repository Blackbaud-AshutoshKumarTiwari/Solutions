namespace TicketManagement.API.DTOs;

public class SearchTicketsRequest
{
    public string? Status { get; set; }

    public string? Priority { get; set; }

    public int? CategoryId { get; set; }

    public string? AssignedTo { get; set; }
}
