using System.ComponentModel.DataAnnotations;

namespace TicketManagement.API.DTOs;

public class TicketRequestBase
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}