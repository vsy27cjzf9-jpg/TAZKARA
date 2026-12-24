using System.ComponentModel.DataAnnotations;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        public TicketStatus Status { get; private set; }
            = TicketStatus.Valid;

        public DateTimeOffset IssuedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public Guid ReservationLineId { get; set; }

        public ReservationLine ReservationLine { get; set; }
            = null!;
    }
}