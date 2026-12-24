using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tazkara.Models;
using Tazkara.Models.Enums;

namespace Tazkara.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<TicketType> TicketTypes => Set<TicketType>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<ReservationLine> ReservationLines => Set<ReservationLine>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<AgentAssignment> AgentAssignments => Set<AgentAssignment>();
        public DbSet<TicketValidation> TicketValidations => Set<TicketValidation>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // USERS
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.NormalizedEmail)
                .IsUnique();

            // CATEGORIES
            builder.Entity<Category>(entity =>
            {
                entity.ToTable("categories");

                entity.HasIndex(c => c.Name)
                    .IsUnique();
            });

            // EVENTS
            builder.Entity<Event>(entity =>
            {
                entity.ToTable("events", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Events_Capacity",
                        "\"Capacity\" > 0");

                    table.HasCheckConstraint(
                        "CK_Events_Dates",
                        "\"EndDate\" > \"StartDate\"");

                    table.HasCheckConstraint(
                        "CK_Events_CancellationDeadline",
                        "\"CancellationDeadline\" <= \"StartDate\"");
                });

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Events)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Organizer)
                    .WithMany()
                    .HasForeignKey(e => e.OrganizerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.Status, e.StartDate });
            });

            // TICKET TYPES
            builder.Entity<TicketType>(entity =>
            {
                entity.ToTable("ticket_types", table =>
                {
                    table.HasCheckConstraint(
                        "CK_TicketTypes_Price",
                        "\"Price\" >= 0");

                    table.HasCheckConstraint(
                        "CK_TicketTypes_Stock",
                        "\"Capacity\" > 0 AND " +
                        "\"ReservedQuantity\" >= 0 AND " +
                        "\"SoldQuantity\" >= 0 AND " +
                        "\"ReservedQuantity\" + \"SoldQuantity\" <= \"Capacity\"");
                });

                entity.HasOne(t => t.Event)
                    .WithMany()
                    .HasForeignKey(t => t.EventId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(t => new { t.EventId, t.Name })
                    .IsUnique();
            });

            // RESERVATIONS
            builder.Entity<Reservation>(entity =>
            {
                entity.ToTable("reservations", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Reservations_Total",
                        "\"TotalAmount\" >= 0");

                    table.HasCheckConstraint(
                        "CK_Reservations_Expiration",
                        "\"ExpiresAt\" > \"CreatedAt\"");
                });

                entity.HasOne(r => r.Client)
                    .WithMany()
                    .HasForeignKey(r => r.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Event)
                    .WithMany()
                    .HasForeignKey(r => r.EventId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(r => new { r.ClientId, r.Status });

                entity.HasIndex(r => new { r.Status, r.ExpiresAt });
            });

            // RESERVATION LINES
            builder.Entity<ReservationLine>(entity =>
            {
                entity.ToTable("reservation_lines", table =>
                {
                    table.HasCheckConstraint(
                        "CK_ReservationLines_Quantity",
                        "\"Quantity\" > 0");

                    table.HasCheckConstraint(
                        "CK_ReservationLines_Price",
                        "\"UnitPrice\" >= 0");
                });

                entity.HasOne(l => l.Reservation)
                    .WithMany(r => r.Lines)
                    .HasForeignKey(l => l.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.TicketType)
                    .WithMany()
                    .HasForeignKey(l => l.TicketTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(l => new
                {
                    l.ReservationId,
                    l.TicketTypeId
                }).IsUnique();
            });

            // PAYMENTS
            builder.Entity<Payment>(entity =>
            {
                entity.ToTable("payments", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Payments_Amount",
                        "\"Amount\" >= 0");
                });

                entity.HasOne(p => p.Reservation)
                    .WithMany(r => r.Payments)
                    .HasForeignKey(p => p.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(p => p.Reference)
                    .IsUnique();

                entity.HasIndex(p => p.ReservationId)
                    .IsUnique()
                    .HasFilter(
                        $"\"Status\" = {(int)PaymentStatus.Successful}");
            });

            // TICKETS
            builder.Entity<Ticket>(entity =>
            {
                entity.ToTable("tickets");

                entity.HasIndex(t => t.Code)
                    .IsUnique();

                entity.HasOne(t => t.ReservationLine)
                    .WithMany(l => l.Tickets)
                    .HasForeignKey(t => t.ReservationLineId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // AGENT ASSIGNMENTS
            builder.Entity<AgentAssignment>(entity =>
            {
                entity.ToTable("agent_assignments");

                entity.HasKey(a => new { a.AgentId, a.EventId });

                entity.HasOne(a => a.Agent)
                    .WithMany()
                    .HasForeignKey(a => a.AgentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Event)
                    .WithMany()
                    .HasForeignKey(a => a.EventId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // TICKET VALIDATIONS
            builder.Entity<TicketValidation>(entity =>
            {
                entity.ToTable("ticket_validations");

                entity.HasOne(v => v.Ticket)
                    .WithOne()
                    .HasForeignKey<TicketValidation>(v => v.TicketId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Agent)
                    .WithMany()
                    .HasForeignKey(v => v.AgentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(v => v.TicketId)
                    .IsUnique();
            });

            // NOTIFICATIONS
            builder.Entity<Notification>(entity =>
            {
                entity.ToTable("notifications");

                entity.HasDiscriminator<string>("Type")
                    .HasValue<ConfirmationNotification>("Confirmation")
                    .HasValue<ReminderNotification>("Reminder")
                    .HasValue<PromotionNotification>("Promotion")
                    .HasValue<CapacityAlertNotification>("CapacityAlert");

                entity.HasOne(n => n.User)
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}