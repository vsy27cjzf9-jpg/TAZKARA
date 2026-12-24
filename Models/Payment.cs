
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

        public void MarkSuccessful()
        {
            EnsurePending();

            if (Amount < 0)
            {
                throw new InvalidOperationException(
                    "Le montant du paiement est invalide.");
            }

            if (string.IsNullOrWhiteSpace(Reference))
            {
                throw new InvalidOperationException(
                    "La référence du paiement est obligatoire.");
            }

            Status = PaymentStatus.Successful;
        }

        public void MarkFailed()
        {
            EnsurePending();

            Status = PaymentStatus.Failed;
        }

        public void Refund()
        {
            if (Status != PaymentStatus.Successful)
            {
                throw new InvalidOperationException(
                    "Seul un paiement réussi peut être remboursé.");
            }

            Status = PaymentStatus.Refunded;
        }

        private void EnsurePending()
        {
            if (Status != PaymentStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Ce paiement n'est plus en attente.");
            }
        }
    }
}
