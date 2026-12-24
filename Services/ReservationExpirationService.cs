

using System.Data;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models.Enums;

namespace Tazkara.Services;

public class ReservationExpirationService
{
    private readonly ApplicationDbContext _context;

    public ReservationExpirationService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> ExpireReservationsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            var now = DateTimeOffset.UtcNow;

            var reservations = await _context.Reservations
                .Include(r => r.Lines)
                    .ThenInclude(l => l.TicketType)
                .Where(r =>
                    r.Status == ReservationStatus.Pending &&
                    r.ExpiresAt <= now)
                .OrderBy(r => r.ExpiresAt)
                .ThenBy(r => r.Id)
                .Take(100)
                .ToListAsync(cancellationToken);

            foreach (var reservation in reservations)
            {
                foreach (var line in reservation.Lines
                    .OrderBy(l => l.TicketTypeId))
                {
                    line.TicketType.Release(line.Quantity);
                }

                reservation.Expire();
            }

            await _context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);

            return reservations.Count;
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
