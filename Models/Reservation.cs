using Microsoft.EntityFrameworkCore;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public class Reservation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Precision(12, 2)]
        public decimal TotalAmount { get; private set; }

        public ReservationStatus Status { get; private set; }
            = ReservationStatus.Pending;

        public DateTimeOffset CreatedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public DateTimeOffset ExpiresAt { get; private set; }
            = DateTimeOffset.UtcNow.AddMinutes(15);

        public Guid ClientId { get; set; }

        public ApplicationUser Client { get; set; } = null!;

        public Guid EventId { get; set; }

        public Event Event { get; set; } = null!;

        public ICollection<ReservationLine> Lines { get; set; }
            = new List<ReservationLine>();

        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}