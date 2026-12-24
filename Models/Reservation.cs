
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

        // Add a ticket type to the reservation
        public void AddLine(TicketType ticketType, int quantity)
        {
            ArgumentNullException.ThrowIfNull(ticketType);

            EnsurePending();

            if (IsExpired())
            {
                throw new InvalidOperationException(
                    "La réservation a expiré.");
            }

            if (quantity < 1 || quantity > 6)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    "La quantité doit être comprise entre 1 et 6.");
            }

            if (ticketType.EventId != EventId)
            {
                throw new InvalidOperationException(
                    "Ce billet appartient à un autre événement.");
            }

            if (Lines.Any(l => l.TicketTypeId == ticketType.Id))
            {
                throw new InvalidOperationException(
                    "Ce type de billet est déjà sélectionné.");
            }

            if (ticketType.Price < 0)
            {
                throw new InvalidOperationException(
                    "Le prix du billet est invalide.");
            }

            var line = new ReservationLine
            {
                ReservationId = Id,
                Reservation = this,
                TicketTypeId = ticketType.Id,
                TicketType = ticketType,
                Quantity = quantity,
                UnitPrice = ticketType.Price
            };

            Lines.Add(line);

            CalculateTotal();
        }

        // Calculate the reservation amount
        private void CalculateTotal()
        {
            TotalAmount = Lines.Sum(
                line => line.CalculateSubtotal());
        }

        // Check expiration
        public bool IsExpired()
        {
            return DateTimeOffset.UtcNow >= ExpiresAt;
        }

        // Confirm after successful payment
        public void Confirm()
        {
            EnsurePending();

            if (IsExpired())
            {
                throw new InvalidOperationException(
                    "La réservation a expiré.");
            }

            if (Lines.Count == 0)
            {
                throw new InvalidOperationException(
                    "La réservation ne contient aucun billet.");
            }

            Status = ReservationStatus.Confirmed;
        }

        // Cancel a pending reservation
        public void Cancel()
        {
            EnsurePending();

            Status = ReservationStatus.Cancelled;
        }

        // Expire an unpaid reservation
        public void Expire()
        {
            EnsurePending();

            if (!IsExpired())
            {
                throw new InvalidOperationException(
                    "La réservation n'a pas encore expiré.");
            }

            Status = ReservationStatus.Expired;
        }

        // Protect reservation state
        private void EnsurePending()
        {
            if (Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Cette réservation n'est plus en attente.");
            }
        }
    }
}
