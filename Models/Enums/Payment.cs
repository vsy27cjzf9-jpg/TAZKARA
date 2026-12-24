using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Precision(12, 2)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;

        public PaymentStatus Status { get; private set; }
            = PaymentStatus.Pending;

        public DateTimeOffset CreatedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public Guid ReservationId { get; set; }

        public Reservation Reservation { get; set; } = null!;
    }
}