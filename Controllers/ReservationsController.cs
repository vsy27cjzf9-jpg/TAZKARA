
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Services;
using Tazkara.ViewModels;

namespace Tazkara.Controllers;

[Authorize(Roles = "Client")]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ReservationService _reservationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReservationsController(
        ApplicationDbContext context,
        ReservationService reservationService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _reservationService = reservationService;
        _userManager = userManager;
    }

    // POST: Reservations/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateReservationViewModel model,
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

        if (!ModelState.IsValid)
        {
            TempData["ReservationError"] =
                "Veuillez vérifier votre sélection de billets.";

            return RedirectToAction(
                "Details",
                "Events",
                new { id = model.EventId });
        }

        try
        {
            var reservationId =
                await _reservationService.CreateAsync(
                    user.Id,
                    model,
                    cancellationToken);

            return RedirectToAction(
                nameof(Confirmation),
                new { id = reservationId });
        }
        catch (InvalidOperationException ex)
        {
            TempData["ReservationError"] = ex.Message;

            return RedirectToAction(
                "Details",
                "Events",
                new { id = model.EventId });
        }
    }

    // GET: Reservations/Confirmation/{id}
    [HttpGet]
    public async Task<IActionResult> Confirmation(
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

        var reservation = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.Event)
            .Include(r => r.Lines)
                .ThenInclude(l => l.TicketType)
            .FirstOrDefaultAsync(
                r => r.Id == id &&
                     r.ClientId == user.Id,
                cancellationToken);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }
}
