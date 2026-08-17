namespace TicketManagement.API.DTOs;

public class TicketResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? AssignedTo { get; set; }

    public string? Priority { get; set; }

    public int? CategoryId { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public List<CommentResponse> Comments { get; set; } = new();
}