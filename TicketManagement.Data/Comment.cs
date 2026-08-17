using System.ComponentModel.DataAnnotations;

namespace TicketManagement.Data;

public class Comment
{
    public int Id { get; set; }

    [Required]
    public int TicketId { get; set; }

    [Required]
    public string CommentText { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    // Navigation property
    public Ticket? Ticket { get; set; }
}