namespace TicketManagement.Data;

using Microsoft.EntityFrameworkCore;
using TicketManagement.Data.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

public class TicketRepository : ITicketRepository
{
    private readonly TicketDbContext ticketDbContext;

    public TicketRepository(
        TicketDbContext ticketDbContext)
    {
        this.ticketDbContext = ticketDbContext;
    }

    public async Task<Ticket> CreateTicketAsync(
        Ticket ticket)
    {
        ticketDbContext.Tickets.Add(ticket);

        await ticketDbContext.SaveChangesAsync();

        return ticket;
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await ticketDbContext.Tickets
            .Include(ticket => ticket.Comments)
            .FirstOrDefaultAsync(ticket => ticket.Id == id);
    }

    public async Task<List<Ticket>> GetTicketsAsync(
        string? status,
        string? sortBy,
        int pageNumber,
        int pageSize)
    {
        var query = ticketDbContext.Tickets.AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        query = sortBy?.ToLower() switch
        {
            "priority" => query.OrderBy(t => t.Priority),
            "title" => query.OrderBy(t => t.Title),
            "createdat" => query.OrderBy(t => t.CreatedDate),
            _ => query.OrderByDescending(t => t.CreatedDate)
        };

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Ticket?> UpdateTicketAsync(
        int id,
        Ticket updatedTicket)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.Title = updatedTicket.Title;
        existingTicket.Description = updatedTicket.Description;
        existingTicket.Priority = updatedTicket.Priority;

        existingTicket.CategoryId = updatedTicket.CategoryId;

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> AssignTicketAsync(
        int id,
        string assignedTo)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        existingTicket.AssignedTo = assignedTo;

        await ticketDbContext.SaveChangesAsync();

        return existingTicket;
    }

    public async Task<Ticket?> CloseTicketAsync(int id)
    {
        Ticket? existingTicket =
            await GetTicketByIdAsync(id);

        if (existingTicket == null)
        {
            return null;
        }

        await ticketDbContext.SaveChangesAsync();

        existingTicket.Status = "Closed";

        return existingTicket;
    }

    public async Task<List<Ticket>> SearchTicketsAsync(
        string? status,
        string? priority,
        int? categoryId,
        string? assignedTo)
    {
        var statusParam = new Microsoft.Data.SqlClient.SqlParameter("@Status", (object?)status ?? DBNull.Value);
        var priorityParam = new Microsoft.Data.SqlClient.SqlParameter("@Priority", (object?)priority ?? DBNull.Value);
        var categoryIdParam = new Microsoft.Data.SqlClient.SqlParameter("@CategoryID", (object?)categoryId ?? DBNull.Value);
        var assignedToParam = new Microsoft.Data.SqlClient.SqlParameter("@AssignedTo", (object?)assignedTo ?? DBNull.Value);

        var tickets = await ticketDbContext.Tickets
            .FromSqlRaw("EXEC dbo.usp_SearchTickets @Status, @Priority, @CategoryID, @AssignedTo",
                statusParam, priorityParam, categoryIdParam, assignedToParam)
            .ToListAsync();

        return tickets;
    }

    public async Task<List<Ticket>> SearchTicketsUsingSPAsync(
        string? status,
        string? priority,
        int? categoryId)
    {
        SqlParameter statusParameter =
            new("@Status", (object?)status ?? DBNull.Value);

        SqlParameter priorityParameter =
            new("@Priority", (object?)priority ?? DBNull.Value);

        SqlParameter categoryIdParameter =
            new("@CategoryID", (object?)categoryId ?? DBNull.Value);

        return await ticketDbContext.Tickets
            .FromSqlRaw(
                "EXEC dbo.usp_SearchTickets @Status, @Priority, @CategoryID",
                statusParameter,
                priorityParameter,
                categoryIdParameter)
            .ToListAsync();
    }

    public async Task<Ticket?> CreateTicketUsingSPAsync(Ticket ticket)
    {
        SqlParameter titleParameter =
            new("@Title", ticket.Title);

        SqlParameter descriptionParameter =
            new("@Description", (object?)ticket.Description ?? DBNull.Value);

        SqlParameter priorityParameter =
            new("@Priority", (object?)ticket.Priority ?? DBNull.Value);

        SqlParameter categoryIdParameter =
            new("@CategoryID", (object?)ticket.CategoryId ?? DBNull.Value);

        SqlParameter createdByParameter =
            new("@CreatedBy", (object?)ticket.CreatedBy ?? DBNull.Value);

        SqlParameter newTicketIdParameter =
            new("@NewTicketId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

        SqlParameter returnValueParameter =
            new()
            {
                ParameterName = "@ReturnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.ReturnValue
            };

        await ticketDbContext.Database.ExecuteSqlRawAsync(
            "EXEC @ReturnValue = dbo.usp_CreateTicket " +
            "@Title, @Description, @Priority, @CategoryID, @CreatedBy, @NewTicketId OUTPUT",
            returnValueParameter,
            titleParameter,
            descriptionParameter,
            priorityParameter,
            categoryIdParameter,
            createdByParameter,
            newTicketIdParameter);

        int statusCode =
            (int)returnValueParameter.Value;

        if (statusCode != 0 ||
            newTicketIdParameter.Value == DBNull.Value)
        {
            return null;
        }

        int newTicketId =
            (int)newTicketIdParameter.Value;

        return await GetTicketByIdAsync(newTicketId);
    }
}