using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;

namespace Tazkara.Controllers;

[Authorize(Roles = "Organizer")]
public class TicketTypesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TicketTypesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Display ticket types.
    [HttpGet]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public async Task<IActionResult> Index(
        Guid eventId,
        CancellationToken ct)
    {
        var organizer = await GetOrganizerAsync();

        if (organizer == null)
            return Forbid();

        var eventEntity = await _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(
                e => e.Id == eventId &&
                     e.OrganizerId == organizer.Id, ct);

        if (eventEntity == null)
            return NotFound();

        var model = new TicketManagementViewModel
        {
            EventId = eventEntity.Id,
            EventTitle = eventEntity.Title,
            EventCapacity = eventEntity.Capacity,
            CanManageTickets = CanManage(eventEntity),

            TicketTypes = await _context.TicketTypes
                .AsNoTracking()
                .Where(t => t.EventId == eventId)
                .OrderBy(t => t.Price)
                .Select(t => new TicketTypeItemViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Price = t.Price,
                    Capacity = t.Capacity,
                    SoldQuantity = t.SoldQuantity,
                    ReservedQuantity = t.ReservedQuantity
                })
                .ToListAsync(ct)
        };

        return View(model);
    }

    // Create a ticket type.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTicketTypeViewModel model,
        CancellationToken ct)
    {
        var organizer = await GetOrganizerAsync();

        if (organizer == null)
            return Forbid();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(
                e => e.Id == model.EventId &&
                     e.OrganizerId == organizer.Id, ct);

        if (eventEntity == null)
            return NotFound();

        if (!CanManage(eventEntity))
            return TicketError(
                model.EventId,
                "Cet événement ne peut plus être modifié.");

        var error = await ValidateTicketAsync(
            model, eventEntity, null, ct);

        if (error != null)
            return TicketError(model.EventId, error);

        var ticketType = new TicketType
        {
            EventId = eventEntity.Id,
            Name = model.Name,
            Price = model.Price,
            Capacity = model.Capacity
        };

        _context.TicketTypes.Add(ticketType);

        try
        {
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is Npgsql.PostgresException)
        {
            return TicketError(
                model.EventId,
                "Impossible d'ajouter le billet. Veuillez réessayer.");
        }

        TempData["TicketSuccess"] =
            "Le type de billet a été ajouté avec succès.";

        return RedirectToAction(
            nameof(Index),
            new { eventId = model.EventId });
    }

    // Edit a ticket type.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditTicketTypeViewModel model,
        CancellationToken ct)
    {
        var organizer = await GetOrganizerAsync();

        if (organizer == null)
            return Forbid();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(
                e => e.Id == model.EventId &&
                     e.OrganizerId == organizer.Id, ct);

        if (eventEntity == null)
            return NotFound();

        if (!CanManage(eventEntity))
            return TicketError(
                model.EventId,
                "Cet événement ne peut plus être modifié.");

        var ticketType = await _context.TicketTypes
            .FirstOrDefaultAsync(
                t => t.Id == model.Id &&
                     t.EventId == eventEntity.Id, ct);

        if (ticketType == null)
            return NotFound();

        if (ticketType.SoldQuantity > 0 ||
            ticketType.ReservedQuantity > 0 ||
            await _context.ReservationLines.AnyAsync(
                l => l.TicketTypeId == ticketType.Id, ct))
        {
            return TicketError(
                model.EventId,
                "Ce billet est associé à des réservations.");
        }

        var error = await ValidateTicketAsync(
            model, eventEntity, ticketType.Id, ct);

        if (error != null)
            return TicketError(model.EventId, error);

        ticketType.Name = model.Name;
        ticketType.Price = model.Price;
        ticketType.Capacity = model.Capacity;

        try
        {
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is Npgsql.PostgresException)
        {
            return TicketError(
                model.EventId,
                "Impossible de modifier le billet. Veuillez réessayer.");
        }

        TempData["TicketSuccess"] =
            "Le type de billet a été modifié avec succès.";

        return RedirectToAction(
            nameof(Index),
            new { eventId = model.EventId });
    }

    // Delete a ticket type.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid eventId,
        CancellationToken ct)
    {
        var organizer = await GetOrganizerAsync();

        if (organizer == null)
            return Forbid();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(
                e => e.Id == eventId &&
                     e.OrganizerId == organizer.Id, ct);

        if (eventEntity == null)
            return NotFound();

        if (!CanManage(eventEntity))
            return TicketError(
                eventId,
                "Cet événement ne peut plus être modifié.");

        var ticketType = await _context.TicketTypes
            .FirstOrDefaultAsync(
                t => t.Id == id &&
                     t.EventId == eventId, ct);

        if (ticketType == null)
            return NotFound();

        var hasReservations = await _context.ReservationLines
            .AnyAsync(l => l.TicketTypeId == id, ct);

        if (hasReservations ||
            ticketType.SoldQuantity > 0 ||
            ticketType.ReservedQuantity > 0)
        {
            return TicketError(
                eventId,
                "Ce billet est associé à des réservations.");
        }

        _context.TicketTypes.Remove(ticketType);

        try
        {
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is Npgsql.PostgresException)
        {
            return TicketError(
                eventId,
                "Impossible de supprimer le billet.");
        }

        TempData["TicketSuccess"] =
            "Le type de billet a été supprimé.";

        return RedirectToAction(
            nameof(Index),
            new { eventId });
    }

    // Shared ticket validation.
    private async Task<string?> ValidateTicketAsync(
        CreateTicketTypeViewModel model,
        Event eventEntity,
        Guid? excludedId,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return "Veuillez vérifier les informations saisies.";
        }

        model.Name = model.Name?.Trim() ?? string.Empty;

        if (model.Name.Length < 2 ||
            model.Name.Length > 100)
        {
            return "Le nom doit contenir entre 2 et 100 caractères.";
        }

        if (model.Price < 0 ||
            model.Price > 1000000 ||
            decimal.Round(model.Price, 2) != model.Price)
        {
            return "Le prix doit être valide avec deux décimales maximum.";
        }

        if (model.Capacity < 1 ||
            model.Capacity > 1000000)
        {
            return "La quantité sélectionnée est invalide.";
        }

        var otherTickets = await _context.TicketTypes
            .Where(t => t.EventId == eventEntity.Id &&
                        (!excludedId.HasValue ||
                         t.Id != excludedId.Value))
            .Select(t => new
            {
                t.Name,
                t.Capacity
            })
            .ToListAsync(ct);

        var duplicate = otherTickets.Any(t =>
            string.Equals(
                t.Name,
                model.Name,
                StringComparison.OrdinalIgnoreCase));

        if (duplicate)
        {
            return "Ce type de billet existe déjà.";
        }

        var allocatedCapacity =
            otherTickets.Sum(t => (long)t.Capacity);

        if (allocatedCapacity + model.Capacity >
            eventEntity.Capacity)
        {
            var remaining =
                eventEntity.Capacity - allocatedCapacity;

            return $"Capacité dépassée. Quantité maximale : {remaining}.";
        }

        return null;
    }

    // Verify organizer identity.
    private async Task<ApplicationUser?> GetOrganizerAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null ||
            !user.IsActive ||
            !await _userManager.IsInRoleAsync(user, "Organizer"))
        {
            return null;
        }

        return user;
    }

    // Verify event status.
    private static bool CanManage(Event eventEntity)
    {
        return eventEntity.Status == EventStatus.Draft &&
               eventEntity.StartDate > DateTimeOffset.UtcNow;
    }

    // Redirect with an error message.
    private IActionResult TicketError(
        Guid eventId,
        string message)
    {
        TempData["TicketError"] = message;

        return RedirectToAction(
            nameof(Index),
            new { eventId });
    }
}