using Microsoft.EntityFrameworkCore;

namespace TicketManagement.Data;

public class TicketDbContext : DbContext
{
    public TicketDbContext(DbContextOptions<TicketDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Ticket entity
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Description)
                .IsRequired();

            entity.Property(t => t.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Open");

            entity.Property(t => t.Priority)
                .HasMaxLength(50);

            entity.Property(t => t.CategoryId)
                .IsRequired(false);

            entity.Property(t => t.AssignedTo)
                .HasMaxLength(100);

            entity.Property(t => t.CreatedBy)
                .HasMaxLength(100);

            entity.Property(t => t.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Configure relationship with Comments
            entity.HasMany(t => t.Comments)
                .WithOne(c => c.Ticket)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Comment entity
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            entity.Property(c => c.TicketId)
                .IsRequired();

            entity.Property(c => c.CommentText)
                .IsRequired();

            entity.Property(c => c.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");
        });
    }
}