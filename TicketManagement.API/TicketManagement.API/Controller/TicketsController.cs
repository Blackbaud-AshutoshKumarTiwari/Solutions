using Microsoft.AspNetCore.Mvc;
using TicketManagement.API.DTOs;
using TicketManagement.Business.Interfaces;
using TicketManagement.Data;

namespace TicketManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService ticketService;

    public TicketsController(ITicketService ticketService)
    {
        this.ticketService = ticketService;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> CreateTicket(
        CreateTicketRequest request)
    {
        Ticket ticket = new()
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            CategoryId = request.CategoryId,
            CreatedBy = request.CreatedBy
        };

        Ticket createdTicket =
            await ticketService.CreateTicketAsync(ticket);

        TicketResponse response =
            MapToTicketResponse(createdTicket);

        return CreatedAtAction(
            nameof(GetTicketDetails),
            new { id = response.Id },
            response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketResponse>> GetTicketDetails(int id)
    {
        Ticket? ticket =
            await ticketService.GetTicketByIdAsync(id);

        if (ticket == null)
        {
            return NotFound("Ticket not found.");
        }

        TicketResponse response =
            MapToTicketResponse(ticket);

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TicketResponse>> UpdateTicket(
        int id,
        UpdateTicketRequest request)
    {
        Ticket ticket = new()
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            CategoryId = request.CategoryId
        };

        Ticket ? updatedTicket =
            await ticketService.UpdateTicketAsync(id, ticket);

        if (updatedTicket == null)
        {
            return NotFound("Ticket not found.");
        }

        TicketResponse response =
            MapToTicketResponse(updatedTicket);

        return Ok(response);
    }

    [HttpPatch("{id}/assign")]
    public async Task<ActionResult<TicketResponse>> AssignTicket(
        int id,
        AssignTicketRequest request)
    {
        Ticket? assignedTicket =
            await ticketService.AssignTicketAsync(
                id,
                request.AssignedTo);

        if (assignedTicket == null)
        {
            return NotFound("Ticket not found.");
        }

        TicketResponse response =
            MapToTicketResponse(assignedTicket);

        return Ok(response);
    }

    [HttpPatch("{id}/close")]
    public async Task<ActionResult<TicketResponse>> CloseTicket(int id)
    {
        Ticket? closedTicket =
            await ticketService.CloseTicketAsync(id);

        if (closedTicket == null)
        {
            return NotFound("Ticket not found.");
        }

        TicketResponse response =
            MapToTicketResponse(closedTicket);

        return Ok(response);
    }

    private static TicketResponse MapToTicketResponse(Ticket ticket)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            
Title = ticket.Title,
            
Description = ticket.Description,
            
Status = ticket.Status,
           
AssignedTo = ticket.AssignedTo,
            
Priority = ticket.Priority,
            
CategoryId = ticket.CategoryId,
CreatedBy = ticket.CreatedBy,

CreatedDate = ticket.CreatedDate,
            Comments = ticket.Comments
                .Select(comment => new CommentResponse
                {
                    Id = comment.Id,
                    CommentText = comment.CommentText,
                    CreatedDate = comment.CreatedDate
                })
                .ToList()
        };
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketResponse>>>
    GetTickets(
    string? status,
    string? sortBy,
    int pageNumber = 1,
    int pageSize = 10)
    {
        var tickets = await ticketService
            .GetTicketsAsync(
                status,
                sortBy,
                pageNumber,
                pageSize);

        List<TicketResponse> response =
            tickets
            .Select(MapToTicketResponse)
            .ToList();

        return Ok(response);
    }

    [HttpPost("search")]
    public async Task<ActionResult<List<TicketResponse>>> SearchTickets(
        [FromBody] SearchTicketsRequest request)
    {
        var tickets = await ticketService
            .SearchTicketsAsync(
                request.Status,
                request.Priority,
                request.CategoryId,
                request.AssignedTo);

        List<TicketResponse> response =
            tickets
            .Select(MapToTicketResponse)
            .ToList();

        return Ok(response);
    }

    [HttpPost("sp")]
    public async Task<ActionResult<TicketResponse>> CreateTicketUsingSP(
    CreateTicketRequest request)
    {
        Ticket ticket = new()
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            CategoryId = request.CategoryId,
            CreatedBy = request.CreatedBy
        };

        Ticket? createdTicket =
            await ticketService.CreateTicketUsingSPAsync(ticket);

        if (createdTicket == null)
        {
            return BadRequest("Ticket creation failed.");
        }

        TicketResponse response =
            MapToTicketResponse(createdTicket);

        return CreatedAtAction(
            nameof(GetTicketDetails),
            new { id = response.Id },
            response);
    }
    [HttpGet("sp/search")]
    public async Task<ActionResult<List<TicketResponse>>> SearchTicketsUsingSP(
    string? status,
    string? priority,
    int? categoryId)
    {
        List<Ticket> tickets =
            await ticketService.SearchTicketsUsingSPAsync(
                status,
                priority,
                categoryId);

        List<TicketResponse> response =
            tickets
                .Select(MapToTicketResponse)
                .ToList();

        return Ok(response);
    }
}