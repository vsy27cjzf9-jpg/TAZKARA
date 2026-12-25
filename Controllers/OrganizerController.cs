using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Tazkara.Controllers;

[Authorize(Roles = "Organizer")]
public class OrganizerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrganizerController(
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
        var organizer = await _userManager.GetUserAsync(User);

        if (organizer == null ||
            !organizer.IsActive ||
            !await _userManager.IsInRoleAsync(organizer, "Organizer"))
        {
            return Forbid();
        }

        var now = DateTimeOffset.UtcNow;

        // Retrieve only events owned by the current organizer.
        var events = await _context.Events
            .AsNoTracking()
            .Where(e => e.OrganizerId == organizer.Id)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new OrganizerEventViewModel
            {
                Id = e.Id,
                Title = e.Title,
                CategoryName = e.Category.Name,
                City = e.City,
                Location = e.Location,
                ImageUrl = e.ImageUrl,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                CreatedAt = e.CreatedAt,
                Status = e.Status,
                Capacity = e.Capacity,

                TicketsSold = _context.TicketTypes
                    .Where(t => t.EventId == e.Id)
                    .Sum(t => (int?)t.SoldQuantity) ?? 0,

                TicketsReserved = _context.TicketTypes
                    .Where(t => t.EventId == e.Id)
                    .Sum(t => (int?)t.ReservedQuantity) ?? 0,

                TicketsAvailable = _context.TicketTypes
                    .Where(t => t.EventId == e.Id)
                    .Sum(t => (int?)(
                        t.Capacity -
                        t.ReservedQuantity -
                        t.SoldQuantity)) ?? 0,

                Revenue = _context.Payments
                    .Where(p =>
                        p.Reservation.EventId == e.Id &&
                        p.Status == PaymentStatus.Successful &&
                        p.Reservation.Status ==
                            ReservationStatus.Confirmed)
                    .Sum(p => (decimal?)p.Amount) ?? 0m,

                CanEdit =
                    e.Status == EventStatus.Draft &&
                    e.StartDate > now,

                CanPublish =
                    e.Status == EventStatus.Draft &&
                    e.StartDate > now,

                CanCancel =
                    (e.Status == EventStatus.Draft ||
                     e.Status == EventStatus.Published) &&
                    e.StartDate > now
            })
            .ToListAsync(cancellationToken);

        // Build dashboard statistics.
        var model = new OrganizerDashboardViewModel
        {
            OrganizerName =
                $"{organizer.FirstName} {organizer.LastName}".Trim(),

            TotalEvents = events.Count,

            PublishedEvents = events.Count(e =>
                e.Status == EventStatus.Published),

            DraftEvents = events.Count(e =>
                e.Status == EventStatus.Draft),

            CancelledEvents = events.Count(e =>
                e.Status == EventStatus.Cancelled),

            CompletedEvents = events.Count(e =>
                e.Status == EventStatus.Completed),

            TotalCapacity = events.Sum(e => e.Capacity),

            TotalTicketsSold = events.Sum(e => e.TicketsSold),

            TotalTicketsReserved = events.Sum(e =>
                e.TicketsReserved),

            TotalTicketsAvailable = events.Sum(e =>
                e.TicketsAvailable),

            TotalRevenue = events.Sum(e => e.Revenue),

            Events = events
        };

        

        return View(model);

        
    }

    // GET: Organizer/Create
[HttpGet]
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public async Task<IActionResult> Create(
    CancellationToken cancellationToken)
{
    var organizer = await _userManager.GetUserAsync(User);

    if (organizer == null ||
        !organizer.IsActive ||
        !await _userManager.IsInRoleAsync(organizer, "Organizer"))
    {
        return Forbid();
    }

    var moroccoTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Casablanca");

    var localNow = TimeZoneInfo.ConvertTime(
        DateTimeOffset.UtcNow, moroccoTimeZone).DateTime;

    var model = new CreateEventViewModel
    {
        StartDate = localNow.Date.AddDays(7).AddHours(18),
        EndDate = localNow.Date.AddDays(7).AddHours(22),
        CancellationDeadline = localNow.Date.AddDays(5),
        Capacity = 100
    };

    await LoadCategoriesAsync(model, cancellationToken);

    return View(model);
}


// POST: Organizer/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    CreateEventViewModel model,
    CancellationToken cancellationToken)
{
    var organizer = await _userManager.GetUserAsync(User);

    if (organizer == null ||
        !organizer.IsActive ||
        !await _userManager.IsInRoleAsync(organizer, "Organizer"))
    {
        return Forbid();
    }

    // Verify category existence.
    if (model.CategoryId.HasValue)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(
                c => c.Id == model.CategoryId.Value,
                cancellationToken);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "La catégorie sélectionnée n'existe pas.");
        }
    }

    // Normalize text fields.
    model.Title = model.Title?.Trim() ?? string.Empty;
    model.Description = model.Description?.Trim() ?? string.Empty;
    model.Location = model.Location?.Trim() ?? string.Empty;
    model.City = model.City?.Trim() ?? string.Empty;
    model.ImageUrl = model.ImageUrl?.Trim();

    if (model.Title.Length < 3)
    {
        ModelState.AddModelError(
            nameof(model.Title),
            "Le titre doit contenir au moins 3 caractères.");
    }

    if (model.Description.Length < 10)
    {
        ModelState.AddModelError(
            nameof(model.Description),
            "La description doit contenir au moins 10 caractères.");
    }

    if (string.IsNullOrWhiteSpace(model.Location))
    {
        ModelState.AddModelError(
            nameof(model.Location),
            "Le lieu est obligatoire.");
    }

    if (string.IsNullOrWhiteSpace(model.City))
    {
        ModelState.AddModelError(
            nameof(model.City),
            "La ville est obligatoire.");
    }

    // Convert Moroccan local dates to UTC.
    var startDate = ConvertMoroccanDateToUtc(
        model.StartDate,
        nameof(model.StartDate),
        ModelState);

    var endDate = ConvertMoroccanDateToUtc(
        model.EndDate,
        nameof(model.EndDate),
        ModelState);

    var cancellationDeadline = ConvertMoroccanDateToUtc(
        model.CancellationDeadline,
        nameof(model.CancellationDeadline),
        ModelState);

    var now = DateTimeOffset.UtcNow;

    if (startDate.HasValue && startDate.Value <= now)
    {
        ModelState.AddModelError(
            nameof(model.StartDate),
            "La date de début doit être dans le futur.");
    }

    if (startDate.HasValue &&
        endDate.HasValue &&
        endDate.Value <= startDate.Value)
    {
        ModelState.AddModelError(
            nameof(model.EndDate),
            "La date de fin doit être postérieure au début.");
    }

    if (startDate.HasValue &&
        cancellationDeadline.HasValue &&
        cancellationDeadline.Value > startDate.Value)
    {
        ModelState.AddModelError(
            nameof(model.CancellationDeadline),
            "La date limite d'annulation est invalide.");
    }

    if (!ModelState.IsValid ||
        !startDate.HasValue ||
        !endDate.HasValue ||
        !cancellationDeadline.HasValue ||
        !model.CategoryId.HasValue)
    {
        await LoadCategoriesAsync(model, cancellationToken);

        return View(model);
    }

    // Create the event using trusted server-side values.
    var newEvent = new Event
    {
        Title = model.Title,
        Description = model.Description,
        Location = model.Location,
        City = model.City,

        ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
            ? null
            : model.ImageUrl,

        CategoryId = model.CategoryId.Value,

        StartDate = startDate.Value,
        EndDate = endDate.Value,
        CancellationDeadline = cancellationDeadline.Value,

        Capacity = model.Capacity,

        // Never accept OrganizerId from the browser.
        OrganizerId = organizer.Id
    };

    _context.Events.Add(newEvent);

    try
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException)
    {
        _context.ChangeTracker.Clear();

        ModelState.AddModelError(
            string.Empty,
            "Impossible d'enregistrer l'événement. Veuillez réessayer.");

        await LoadCategoriesAsync(model, cancellationToken);

        return View(model);
    }

    TempData["OrganizerSuccess"] =
        "Votre événement a été créé avec succès en tant que brouillon.";

    return RedirectToAction(nameof(Index));
}


// Load categories from PostgreSQL.
private async Task LoadCategoriesAsync(
    CreateEventViewModel model,
    CancellationToken cancellationToken)
{
    model.Categories = await _context.Categories
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        })
        .ToListAsync(cancellationToken);
}


// Convert Moroccan local time to UTC safely.
private static DateTimeOffset? ConvertMoroccanDateToUtc(
    DateTime? value,
    string fieldName,
    ModelStateDictionary modelState)
{
    if (!value.HasValue)
    {
        modelState.AddModelError(
            fieldName,
            "Cette date est obligatoire.");

        return null;
    }

    var timeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Casablanca");

    var localDate = DateTime.SpecifyKind(
        value.Value,
        DateTimeKind.Unspecified);

    if (timeZone.IsInvalidTime(localDate))
    {
        modelState.AddModelError(
            fieldName,
            "Cette heure locale n'existe pas.");

        return null;
    }

    if (timeZone.IsAmbiguousTime(localDate))
    {
        modelState.AddModelError(
            fieldName,
            "Cette heure locale est ambiguë. Choisissez une autre heure.");

        return null;
    }

    try
    {
        var utcDate = TimeZoneInfo.ConvertTimeToUtc(
            localDate,
            timeZone);

        return new DateTimeOffset(utcDate, TimeSpan.Zero);
    }
    catch (ArgumentException)
    {
        modelState.AddModelError(
            fieldName,
            "La date sélectionnée est invalide.");

        return null;
    }
}
// GET: Organizer/Edit/{id}
[HttpGet]
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public async Task<IActionResult> Edit(
    Guid id,
    CancellationToken cancellationToken)
{
    var organizer = await _userManager.GetUserAsync(User);

    if (organizer == null ||
        !organizer.IsActive ||
        !await _userManager.IsInRoleAsync(organizer, "Organizer"))
    {
        return Forbid();
    }

    var eventEntity = await _context.Events
        .AsNoTracking()
        .FirstOrDefaultAsync(
            e => e.Id == id &&
                 e.OrganizerId == organizer.Id,
            cancellationToken);

    if (eventEntity == null)
    {
        return NotFound();
    }

    if (eventEntity.Status != EventStatus.Draft ||
        eventEntity.StartDate <= DateTimeOffset.UtcNow)
    {
        TempData["OrganizerError"] =
            "Cet événement ne peut plus être modifié.";

        return RedirectToAction(nameof(Index));
    }

    var timeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Casablanca");

    var model = new EditEventViewModel
    {
        Id = eventEntity.Id,
        Title = eventEntity.Title,
        Description = eventEntity.Description,
        Location = eventEntity.Location,
        City = eventEntity.City,
        ImageUrl = eventEntity.ImageUrl,
        CategoryId = eventEntity.CategoryId,
        Capacity = eventEntity.Capacity,

        StartDate = TimeZoneInfo.ConvertTime(
            eventEntity.StartDate, timeZone).DateTime,

        EndDate = TimeZoneInfo.ConvertTime(
            eventEntity.EndDate, timeZone).DateTime,

        CancellationDeadline = TimeZoneInfo.ConvertTime(
            eventEntity.CancellationDeadline, timeZone).DateTime
    };

    await LoadCategoriesAsync(model, cancellationToken);

    return View(model);
}


// POST: Organizer/Edit/{id}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    Guid id,
    EditEventViewModel model,
    CancellationToken cancellationToken)
{
    var organizer = await _userManager.GetUserAsync(User);

    if (organizer == null ||
        !organizer.IsActive ||
        !await _userManager.IsInRoleAsync(organizer, "Organizer"))
    {
        return Forbid();
    }

    if (id == Guid.Empty || id != model.Id)
    {
        return BadRequest();
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable,
            cancellationToken);

    var eventEntity = await _context.Events
        .FirstOrDefaultAsync(
            e => e.Id == id &&
                 e.OrganizerId == organizer.Id,
            cancellationToken);

    if (eventEntity == null)
    {
        return NotFound();
    }

    if (eventEntity.Status != EventStatus.Draft ||
        eventEntity.StartDate <= DateTimeOffset.UtcNow)
    {
        TempData["OrganizerError"] =
            "Cet événement ne peut plus être modifié.";

        return RedirectToAction(nameof(Index));
    }

    // Normalize submitted information.
    model.Title = model.Title?.Trim() ?? string.Empty;
    model.Description = model.Description?.Trim() ?? string.Empty;
    model.Location = model.Location?.Trim() ?? string.Empty;
    model.City = model.City?.Trim() ?? string.Empty;
    model.ImageUrl = model.ImageUrl?.Trim();

    if (model.Title.Length < 3)
    {
        ModelState.AddModelError(
            nameof(model.Title),
            "Le titre doit contenir au moins 3 caractères.");
    }

    if (model.Description.Length < 10)
    {
        ModelState.AddModelError(
            nameof(model.Description),
            "La description doit contenir au moins 10 caractères.");
    }

    if (string.IsNullOrWhiteSpace(model.Location))
    {
        ModelState.AddModelError(
            nameof(model.Location),
            "Le lieu est obligatoire.");
    }

    if (string.IsNullOrWhiteSpace(model.City))
    {
        ModelState.AddModelError(
            nameof(model.City),
            "La ville est obligatoire.");
    }

    // Verify category.
    if (model.CategoryId.HasValue)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(
                c => c.Id == model.CategoryId.Value,
                cancellationToken);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "La catégorie sélectionnée n'existe pas.");
        }
    }

    // Convert local dates to UTC.
    var startDate = ConvertMoroccanDateToUtc(
        model.StartDate,
        nameof(model.StartDate),
        ModelState);

    var endDate = ConvertMoroccanDateToUtc(
        model.EndDate,
        nameof(model.EndDate),
        ModelState);

    var cancellationDeadline = ConvertMoroccanDateToUtc(
        model.CancellationDeadline,
        nameof(model.CancellationDeadline),
        ModelState);

    if (startDate.HasValue &&
        startDate.Value <= DateTimeOffset.UtcNow)
    {
        ModelState.AddModelError(
            nameof(model.StartDate),
            "La date de début doit être dans le futur.");
    }

    if (startDate.HasValue &&
        endDate.HasValue &&
        endDate.Value <= startDate.Value)
    {
        ModelState.AddModelError(
            nameof(model.EndDate),
            "La date de fin doit être postérieure au début.");
    }

    if (startDate.HasValue &&
        cancellationDeadline.HasValue &&
        cancellationDeadline.Value > startDate.Value)
    {
        ModelState.AddModelError(
            nameof(model.CancellationDeadline),
            "La date limite d'annulation est invalide.");
    }

    // Prevent capacity conflicts with configured tickets.
    var allocatedCapacity = await _context.TicketTypes
        .Where(t => t.EventId == id)
        .SumAsync(t => (long)t.Capacity, cancellationToken);

    if (model.Capacity < allocatedCapacity)
    {
        ModelState.AddModelError(
            nameof(model.Capacity),
            $"La capacité ne peut pas être inférieure à " +
            $"{allocatedCapacity} billets configurés.");
    }

    if (!ModelState.IsValid ||
        !startDate.HasValue ||
        !endDate.HasValue ||
        !cancellationDeadline.HasValue ||
        !model.CategoryId.HasValue)
    {
        await transaction.RollbackAsync(cancellationToken);
        await LoadCategoriesAsync(model, cancellationToken);

        return View(model);
    }

    // Update only authorized properties.
    eventEntity.Title = model.Title;
    eventEntity.Description = model.Description;
    eventEntity.Location = model.Location;
    eventEntity.City = model.City;

    eventEntity.ImageUrl =
        string.IsNullOrWhiteSpace(model.ImageUrl)
            ? null
            : model.ImageUrl;

    eventEntity.CategoryId = model.CategoryId.Value;
    eventEntity.Capacity = model.Capacity;

    eventEntity.StartDate = startDate.Value;
    eventEntity.EndDate = endDate.Value;
    eventEntity.CancellationDeadline =
        cancellationDeadline.Value;

    try
    {
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
    catch (Exception ex) when (
        ex is DbUpdateException ||
        ex is Npgsql.PostgresException)
    {
        await transaction.RollbackAsync(cancellationToken);

        _context.ChangeTracker.Clear();

        ModelState.AddModelError(
            string.Empty,
            "Impossible de modifier l'événement. Veuillez réessayer.");

        await LoadCategoriesAsync(model, cancellationToken);

        return View(model);
    }

    TempData["OrganizerSuccess"] =
        "Votre événement a été modifié avec succès.";

    return RedirectToAction(nameof(Index));
}


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
    {
        var organizer = await _userManager.GetUserAsync(User);
        if (organizer == null || !organizer.IsActive ||
            !await _userManager.IsInRoleAsync(organizer, "Organizer"))
            return Forbid();

        if (id == Guid.Empty) return BadRequest();

        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable, cancellationToken);

            var eventEntity = await _context.Events.FirstOrDefaultAsync(
                e => e.Id == id && e.OrganizerId == organizer.Id, cancellationToken);
            if (eventEntity == null) return NotFound();

            var now = DateTimeOffset.UtcNow;
            if (eventEntity.Status != EventStatus.Draft)
            {
                TempData["OrganizerError"] = "Seuls les événements en brouillon peuvent être publiés.";
                return RedirectToAction(nameof(Index));
            }
            if (eventEntity.StartDate <= now ||
                eventEntity.EndDate <= eventEntity.StartDate ||
                eventEntity.CancellationDeadline <= now ||
                eventEntity.CancellationDeadline > eventEntity.StartDate)
            {
                TempData["OrganizerError"] = "Les dates de l'événement ne sont pas valides.";
                return RedirectToAction(nameof(Index));
            }
            var ticketTypes = await _context.TicketTypes.Where(t => t.EventId == id)
                .ToListAsync(cancellationToken);
            if (ticketTypes.Count == 0)
            {
                TempData["OrganizerError"] = "Ajoutez au moins un type de billet avant la publication.";
                return RedirectToAction(nameof(Index));
            }
            if (ticketTypes.Any(t => t.Capacity <= 0 || t.Price < 0 ||
                t.Price > 1000000 || decimal.Round(t.Price, 2) != t.Price))
            {
                TempData["OrganizerError"] = "La configuration des billets est invalide.";
                return RedirectToAction(nameof(Index));
            }
            var allocatedCapacity = ticketTypes.Sum(t => (long)t.Capacity);
            if (allocatedCapacity > eventEntity.Capacity || allocatedCapacity <= 0)
            {
                TempData["OrganizerError"] = "La capacité des billets est invalide.";
                return RedirectToAction(nameof(Index));
            }
            eventEntity.Publish();
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            TempData["OrganizerSuccess"] = "Votre événement a été publié avec succès !";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException)
        {
            _context.ChangeTracker.Clear();
            TempData["OrganizerError"] = "Cet événement ne peut pas être publié.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DbUpdateException || ex is Npgsql.PostgresException)
        {
            _context.ChangeTracker.Clear();
            TempData["OrganizerError"] = "La publication a échoué. Veuillez réessayer.";
            return RedirectToAction(nameof(Index));
        }
    }
}