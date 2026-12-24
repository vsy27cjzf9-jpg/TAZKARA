


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;

namespace Tazkara.Controllers;

[Authorize(Roles = "Client")]
public class ClientController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ClientController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null || !user.IsActive)
        {
            return Forbid();
        }

        if (!await _userManager.IsInRoleAsync(user, "Client"))
        {
            return Forbid();
        }

        var now = DateTimeOffset.UtcNow;

        // ==========================================
        // HISTORIQUE DES RESERVATIONS
        // ==========================================

        var reservations = await _context.Reservations
            .AsNoTracking()
            .Where(r => r.ClientId == user.Id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ClientReservationViewModel
            {
                Id = r.Id,
                EventId = r.EventId,
                EventTitle = r.Event.Title,
                City = r.Event.City,
                ImageUrl = r.Event.ImageUrl,
                EventDate = r.Event.StartDate,
                CreatedAt = r.CreatedAt,
                ExpiresAt = r.ExpiresAt,

                Status =
                    r.Status == ReservationStatus.Pending &&
                    r.ExpiresAt <= now
                        ? ReservationStatus.Expired
                        : r.Status,

                TotalAmount = r.TotalAmount,

                TicketQuantity = r.Lines.Sum(l => l.Quantity),

                PaymentId = r.Payments
                    .Where(p =>
                        p.Status == PaymentStatus.Successful)
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => (Guid?)p.Id)
                    .FirstOrDefault(),

                CanPay =
                    r.Status == ReservationStatus.Pending &&
                    r.ExpiresAt > now &&
                    r.Event.Status == EventStatus.Published &&
                    r.Event.StartDate > now
            })
            .ToListAsync(cancellationToken);

        // ==========================================
        // HISTORIQUE DES BILLETS
        // ==========================================

        var tickets = await _context.Tickets
            .AsNoTracking()
            .Where(t =>
                t.ReservationLine.Reservation.ClientId == user.Id)
            .OrderByDescending(t => t.IssuedAt)
            .Select(t => new ClientTicketViewModel
            {
                Id = t.Id,

                ReservationId =
                    t.ReservationLine.ReservationId,

                EventTitle =
                    t.ReservationLine.Reservation.Event.Title,

                TicketType =
                    t.ReservationLine.TicketType.Name,

                Location =
                    t.ReservationLine.Reservation.Event.Location,

                City =
                    t.ReservationLine.Reservation.Event.City,

                EventDate =
                    t.ReservationLine.Reservation.Event.StartDate,

                IssuedAt = t.IssuedAt,

                Price = t.ReservationLine.UnitPrice,

                Status = t.Status,

                CanDownload =
                    t.Status == TicketStatus.Valid &&
                    t.ReservationLine.Reservation.Status ==
                        ReservationStatus.Confirmed &&
                    t.ReservationLine.Reservation.Event.Status ==
                        EventStatus.Published &&
                    t.ReservationLine.Reservation.Payments.Any(
                        p => p.Status == PaymentStatus.Successful)
            })
            .ToListAsync(cancellationToken);

        // ==========================================
        // STATISTIQUES FINANCIERES
        // ==========================================

        var totalSpent = await _context.Payments
            .AsNoTracking()
            .Where(p =>
                p.Reservation.ClientId == user.Id &&
                p.Status == PaymentStatus.Successful)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken)
            ?? 0m;

        // ==========================================
        // CONSTRUCTION DU VIEWMODEL
        // ==========================================

        var model = new ClientDashboardViewModel
        {
            ClientName = $"{user.FirstName} {user.LastName}",

            TotalReservations = reservations.Count,

            ConfirmedReservations = reservations.Count(r =>
                r.Status == ReservationStatus.Confirmed),

            PendingReservations = reservations.Count(r =>
                r.Status == ReservationStatus.Pending),

            TotalTickets = tickets.Count,

            ValidTickets = tickets.Count(t => t.CanDownload),

            TotalSpent = totalSpent,

            Reservations = reservations,

            Tickets = tickets
        };

        return View(model);
    }
}
