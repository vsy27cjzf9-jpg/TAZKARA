namespace Tazkara.Models
{
    public class AgentAssignment
    {
        public Guid AgentId { get; set; }

        public ApplicationUser Agent { get; set; } = null!;

        public Guid EventId { get; set; }

        public Event Event { get; set; } = null!;

        public DateTimeOffset AssignedAt { get; set; }
            = DateTimeOffset.UtcNow;
    }
}