
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;

namespace Tazkara.Controllers;

[AllowAnonymous]
public class EventsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EventsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        Guid id,
        CancellationToken cancellationToken)
    {
        // Validate the event identifier
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var now = DateTimeOffset.UtcNow;

        // Retrieve public and upcoming event
        var model = await _context.Events
            .AsNoTracking()
            .Where(e =>
                e.Id == id &&
                e.Status == EventStatus.Published &&
                e.StartDate >= now)
            .Select(e => new EventDetailsViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Location = e.Location,
                City = e.City,

                CategoryName = e.Category.Name,

                OrganizerName =
                    e.Organizer.FirstName + " " +
                    e.Organizer.LastName,

                ImageUrl = e.ImageUrl,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                CancellationDeadline =
                    e.CancellationDeadline,

                Capacity = e.Capacity
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Event does not exist or is not public
        if (model == null)
        {
            return NotFound();
        }

        // Retrieve ticket types
        model.TicketTypes = await _context.TicketTypes
            .AsNoTracking()
            .Where(t => t.EventId == id)
            .OrderBy(t => t.Price)
            .ThenBy(t => t.Name)
            .Select(t => new TicketTypeViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Price = t.Price,
                Capacity = t.Capacity,

                AvailableQuantity =
                    t.Capacity -
                    t.ReservedQuantity -
                    t.SoldQuantity
            })
            .ToListAsync(cancellationToken);

        return View(model);
    }
}
