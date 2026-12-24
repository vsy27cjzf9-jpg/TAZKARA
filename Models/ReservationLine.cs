using Microsoft.EntityFrameworkCore;

namespace Tazkara.Models
{
    public class ReservationLine
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int Quantity { get; set; }

        [Precision(12, 2)]
        public decimal UnitPrice { get; set; }

        public decimal CalculateSubtotal()
        {
            return Quantity * UnitPrice;
        }

        public Guid ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;

        public Guid TicketTypeId { get; set; }

        public TicketType TicketType { get; set; } = null!;

        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}