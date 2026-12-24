
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.Services;

namespace Tazkara.Controllers;

[Authorize(Roles = "Client")]
public class TicketsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly QrCodeService _qrCodeService;
    private readonly TicketPdfService _ticketPdfService;

    public TicketsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        QrCodeService qrCodeService,
        TicketPdfService ticketPdfService)
    {
        _context = context;
        _userManager = userManager;
        _qrCodeService = qrCodeService;
        _ticketPdfService = ticketPdfService;
    }

    // ==========================================
    // AFFICHAGE DU QR CODE
    // ==========================================

    [HttpGet]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public async Task<IActionResult> QrCode(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);

        if (user == null || !user.IsActive)
        {
            return Forbid();
        }

        if (!await _userManager.IsInRoleAsync(user, "Client"))
        {
            return Forbid();
        }

        var ticket = await _context.Tickets
            .AsNoTracking()
            .Where(t =>
                t.Id == id &&
                t.Status == TicketStatus.Valid &&
                t.ReservationLine.Reservation.ClientId == user.Id &&
                t.ReservationLine.Reservation.Status ==
                    ReservationStatus.Confirmed &&
                t.ReservationLine.Reservation.Event.Status ==
                    EventStatus.Published &&
                t.ReservationLine.Reservation.Payments.Any(
                    p => p.Status == PaymentStatus.Successful))
            .Select(t => new
            {
                t.Code
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (ticket == null)
        {
            return NotFound();
        }

        byte[] qrCodeImage =
            _qrCodeService.Generate(ticket.Code);

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(qrCodeImage, "image/png");
    }

    // ==========================================
    // TELECHARGEMENT DU BILLET PDF
    // ==========================================

    [HttpGet]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public async Task<IActionResult> DownloadPdf(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);

        if (user == null || !user.IsActive)
        {
            return Forbid();
        }

        if (!await _userManager.IsInRoleAsync(user, "Client"))
        {
            return Forbid();
        }

        var ticket = await _context.Tickets
            .AsNoTracking()
            .Include(t => t.ReservationLine)
                .ThenInclude(l => l.TicketType)
            .Include(t => t.ReservationLine)
                .ThenInclude(l => l.Reservation)
                    .ThenInclude(r => r.Event)
            .Include(t => t.ReservationLine)
                .ThenInclude(l => l.Reservation)
                    .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.Status == TicketStatus.Valid &&
                t.ReservationLine.Reservation.ClientId == user.Id &&
                t.ReservationLine.Reservation.Status ==
                    ReservationStatus.Confirmed &&
                t.ReservationLine.Reservation.Event.Status ==
                    EventStatus.Published &&
                t.ReservationLine.Reservation.Payments.Any(
                    p => p.Status == PaymentStatus.Successful),
                cancellationToken);

        if (ticket == null)
        {
            return NotFound();
        }

        byte[] pdf = _ticketPdfService.Generate(ticket);

        string fileName =
            $"TAZKARA-Ticket-{ticket.Id:N}.pdf";

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(pdf, "application/pdf", fileName);
    }
}

