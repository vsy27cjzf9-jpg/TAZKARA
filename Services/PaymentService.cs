


using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;

namespace Tazkara.Services;

public class PaymentService
{
    private readonly ApplicationDbContext _context;

    public PaymentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> ProcessPaymentAsync(
        Guid reservationId,
        Guid clientId,
        CancellationToken cancellationToken = default)
    {
        if (reservationId == Guid.Empty ||
            clientId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Informations de paiement invalides.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            var clientExists = await _context.Users
                .AnyAsync(
                    u => u.Id == clientId && u.IsActive,
                    cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException(
                    "Compte client indisponible.");
            }

            var reservation = await _context.Reservations
                .Include(r => r.Event)
                .Include(r => r.Lines)
                    .ThenInclude(l => l.TicketType)
                .Include(r => r.Payments)
                .FirstOrDefaultAsync(
                    r => r.Id == reservationId &&
                         r.ClientId == clientId,
                    cancellationToken);

            if (reservation == null)
            {
                throw new InvalidOperationException(
                    "Réservation introuvable.");
            }

            var existingPayment = reservation.Payments
                .FirstOrDefault(
                    p => p.Status == PaymentStatus.Successful);

            if (existingPayment != null &&
                reservation.Status == ReservationStatus.Confirmed)
            {
                await transaction.CommitAsync(cancellationToken);

                return existingPayment.Id;
            }

            if (existingPayment != null)
            {
                throw new InvalidOperationException(
                    "État du paiement incohérent.");
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Cette réservation ne peut plus être payée.");
            }

            if (reservation.IsExpired())
            {
                throw new InvalidOperationException(
                    "Votre réservation a expiré.");
            }

            if (reservation.Event.Status != EventStatus.Published ||
                reservation.Event.StartDate <= DateTimeOffset.UtcNow)
            {
                throw new InvalidOperationException(
                    "Cet événement n'est plus disponible.");
            }

            if (reservation.Lines.Count == 0)
            {
                throw new InvalidOperationException(
                    "Aucun billet dans cette réservation.");
            }

            decimal expectedAmount = reservation.Lines
                .Sum(line => line.CalculateSubtotal());

            if (expectedAmount != reservation.TotalAmount ||
                expectedAmount < 0)
            {
                throw new InvalidOperationException(
                    "Le montant de la réservation est invalide.");
            }

            // Paiement simulé : aucune transaction bancaire réelle.
            var payment = new Payment
            {
                ReservationId = reservation.Id,
                Reservation = reservation,
                Amount = expectedAmount,
                Reference = $"SIM-{Guid.NewGuid():N}"
            };

            payment.MarkSuccessful();

            foreach (var line in reservation.Lines
                .OrderBy(l => l.TicketTypeId))
            {
                if (line.Quantity <= 0 ||
                    line.Quantity > 6 ||
                    line.TicketType.EventId != reservation.EventId)
                {
                    throw new InvalidOperationException(
                        "Ligne de réservation invalide.");
                }

                line.TicketType.ConfirmSale(line.Quantity);

                for (int i = 0; i < line.Quantity; i++)
                {
                    var ticket = new Ticket
                    {
                        ReservationLineId = line.Id,
                        ReservationLine = line
                    };

                    _context.Tickets.Add(ticket);
                }
            }

            reservation.Confirm();

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return payment.Id;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  (pg.SqlState == "40001" ||
                   pg.SqlState == "40P01"))
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _context.ChangeTracker.Clear();

            throw new InvalidOperationException(
                "Une opération concurrente a été détectée. Veuillez réessayer.",
                ex);
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001" ||
                  ex.SqlState == "40P01")
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _context.ChangeTracker.Clear();

            throw new InvalidOperationException(
                "Une opération concurrente a été détectée. Veuillez réessayer.",
                ex);
        }
        catch
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _context.ChangeTracker.Clear();

            throw;
        }
    }
}
