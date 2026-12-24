namespace Tazkara.Models
{
    public class TicketValidation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TicketId { get; set; }

        public Ticket Ticket { get; set; } = null!;

        public Guid AgentId { get; set; }

        public ApplicationUser Agent { get; set; } = null!;

        public DateTimeOffset ValidatedAt { get; private set; }
            = DateTimeOffset.UtcNow;
    }
}