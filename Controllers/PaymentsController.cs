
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
public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PaymentService _paymentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public PaymentsController(
        ApplicationDbContext context,
        PaymentService paymentService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _paymentService = paymentService;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(
        Guid reservationId,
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

        if (reservationId == Guid.Empty)
        {
            return BadRequest();
        }

        try
        {
            var paymentId =
                await _paymentService.ProcessPaymentAsync(
                    reservationId,
                    user.Id,
                    cancellationToken);

            return RedirectToAction(
                nameof(Success),
                new { id = paymentId });
        }
        catch (InvalidOperationException ex)
        {
            TempData["PaymentError"] = ex.Message;

            return RedirectToAction(
                "Confirmation",
                "Reservations",
                new { id = reservationId });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Success(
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

        var payment = await _context.Payments
            .AsNoTracking()
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Event)
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Lines)
                    .ThenInclude(l => l.TicketType)
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Lines)
                    .ThenInclude(l => l.Tickets)
            .FirstOrDefaultAsync(
                p => p.Id == id &&
                     p.Reservation.ClientId == user.Id &&
                     p.Status == PaymentStatus.Successful &&
                     p.Reservation.Status ==
                         ReservationStatus.Confirmed,
                cancellationToken);

        if (payment == null)
        {
            return NotFound();
        }

        return View(payment);
    }
}
