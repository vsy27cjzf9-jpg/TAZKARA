
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Code { get; private set; }
            = GenerateSecureCode();

        public TicketStatus Status { get; private set; }
            = TicketStatus.Valid;

        public DateTimeOffset IssuedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public Guid ReservationLineId { get; set; }

        public ReservationLine ReservationLine { get; set; }
            = null!;

        private static string GenerateSecureCode()
        {
            byte[] randomBytes =
                RandomNumberGenerator.GetBytes(32);

            return Convert.ToHexString(randomBytes);
        }

        public void MarkUsed()
        {
            if (Status != TicketStatus.Valid)
            {
                throw new InvalidOperationException(
                    "Ce billet n'est plus valide.");
            }

            Status = TicketStatus.Used;
        }

        public void Cancel()
        {
            if (Status != TicketStatus.Valid)
            {
                throw new InvalidOperationException(
                    "Seul un billet valide peut être annulé.");
            }

            Status = TicketStatus.Cancelled;
        }

        public bool IsValid()
        {
            return Status == TicketStatus.Valid;
        }
    }
}
