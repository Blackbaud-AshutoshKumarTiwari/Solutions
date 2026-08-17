using System.ComponentModel.DataAnnotations;

namespace TicketManagement.Data;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Open";

    [MaxLength(50)]
    public string? Priority { get; set; }

    public int? CategoryId { get; set; }

    [MaxLength(100)]
    public string? AssignedTo { get; set; }

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    // Navigation property
    public List<Comment> Comments { get; set; } = new();
}