namespace TicketManagement.API.DTOs;

public class CommentResponse
{
    public int Id { get; set; }

    public string CommentText { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}
