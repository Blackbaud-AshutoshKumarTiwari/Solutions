using System.ComponentModel.DataAnnotations;

namespace TicketManagement.API.DTOs;

public class AssignTicketRequest
{
    [Required]
    [MaxLength(100)]
    public string AssignedTo { get; set; } = string.Empty;
}