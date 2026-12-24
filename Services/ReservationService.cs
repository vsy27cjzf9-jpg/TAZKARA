


using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;

namespace Tazkara.Services;

public class ReservationService
{
    private readonly ApplicationDbContext _context;

    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> CreateAsync(
        Guid clientId,
        CreateReservationViewModel request,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate the request

        if (clientId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Client invalide.");
        }

        if (request.EventId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Événement invalide.");
        }

        if (request.Items == null ||
            request.Items.Count == 0 ||
            request.Items.Count > 20)
        {
            throw new InvalidOperationException(
                "Sélection de billets invalide.");
        }

        if (request.Items.Any(item =>
            item.TicketTypeId == Guid.Empty ||
            item.Quantity < 1 ||
            item.Quantity > 6))
        {
            throw new InvalidOperationException(
                "Quantité ou type de billet invalide.");
        }

        if (request.Items
            .Select(item => item.TicketTypeId)
            .Distinct()
            .Count() != request.Items.Count)
        {
            throw new InvalidOperationException(
                "Types de billets en double.");
        }

        // 2. Start a serializable transaction

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // 3. Verify the event

            var eventEntity = await _context.Events
                .FirstOrDefaultAsync(
                    e => e.Id == request.EventId,
                    cancellationToken);

            if (eventEntity == null)
            {
                throw new InvalidOperationException(
                    "Événement introuvable.");
            }

            if (eventEntity.Status != EventStatus.Published)
            {
                throw new InvalidOperationException(
                    "Cet événement n'est pas disponible.");
            }

            if (eventEntity.StartDate <= DateTimeOffset.UtcNow)
            {
                throw new InvalidOperationException(
                    "Cet événement a déjà commencé.");
            }

            // 4. Verify the client

            var clientExists = await _context.Users
                .AnyAsync(
                    u => u.Id == clientId && u.IsActive,
                    cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException(
                    "Compte client indisponible.");
            }

            // 5. Retrieve ticket types from PostgreSQL

            var ticketTypes = await _context.TicketTypes
                .Where(t => t.EventId == request.EventId)
                .OrderBy(t => t.Id)
                .ToListAsync(cancellationToken);

            var requestedIds = request.Items
                .Select(item => item.TicketTypeId)
                .ToHashSet();

            var selectedTickets = ticketTypes
                .Where(t => requestedIds.Contains(t.Id))
                .ToDictionary(t => t.Id);

            if (selectedTickets.Count != requestedIds.Count)
            {
                throw new InvalidOperationException(
                    "Un ou plusieurs billets sont invalides.");
            }

            // 6. Verify global event capacity

            long occupiedCapacity = ticketTypes.Sum(
                t => (long)t.ReservedQuantity + t.SoldQuantity);

            long requestedQuantity = request.Items.Sum(
                item => (long)item.Quantity);

            if (occupiedCapacity + requestedQuantity >
                eventEntity.Capacity)
            {
                throw new InvalidOperationException(
                    "Capacité maximale de l'événement atteinte.");
            }

            // 7. Create the reservation

            var reservation = new Reservation
            {
                ClientId = clientId,
                EventId = eventEntity.Id
            };

            // 8. Reserve stock and calculate the total

            foreach (var item in request.Items
                .OrderBy(item => item.TicketTypeId))
            {
                var ticketType =
                    selectedTickets[item.TicketTypeId];

                ticketType.Reserve(item.Quantity);

                reservation.AddLine(
                    ticketType,
                    item.Quantity);
            }

            if (reservation.TotalAmount > 9999999999.99m)
            {
                throw new InvalidOperationException(
                    "Montant de réservation trop élevé.");
            }

            // 9. Save all changes

            _context.Reservations.Add(reservation);

            await _context.SaveChangesAsync(
                cancellationToken);

            // 10. Commit the transaction

            await transaction.CommitAsync(
                cancellationToken);

            return reservation.Id;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState == "40001")
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _context.ChangeTracker.Clear();

            throw new InvalidOperationException(
                "Le stock a changé. Veuillez réessayer.",
                ex);
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            _context.ChangeTracker.Clear();

            throw new InvalidOperationException(
                "Le stock a changé. Veuillez réessayer.",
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
