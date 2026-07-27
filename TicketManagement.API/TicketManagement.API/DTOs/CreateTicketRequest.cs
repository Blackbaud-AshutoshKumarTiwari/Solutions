using System.ComponentModel.DataAnnotations;

namespace TicketManagement.API.DTOs;

public class CreateTicketRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}