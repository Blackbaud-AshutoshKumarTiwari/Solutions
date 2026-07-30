namespace TicketManagement.API.DTOs;

public class TicketResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? AssignedTo { get; set; }

    public DateTime CreatedDate { get; set; }
}
