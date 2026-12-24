
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tazkara.Data;
using Tazkara.Models;
using Tazkara.Models.Enums;
using Tazkara.ViewModels;

namespace Tazkara.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? city,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        search = search?.Trim();
        city = city?.Trim();

        var publicEvents = _context.Events
            .AsNoTracking()
            .Where(e =>
                e.Status == EventStatus.Published &&
                e.StartDate >= now);

        var query = publicEvents;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();

            query = query.Where(e =>
                e.Title.ToLower().Contains(term) ||
                e.Location.ToLower().Contains(term) ||
                e.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(e => e.City == city);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(e =>
                e.CategoryId == categoryId.Value);
        }

        var events = await query
            .OrderBy(e => e.StartDate)
            .ThenBy(e => e.Id)
            .Take(24)
            .Select(e => new EventCardViewModel
            {
                Id = e.Id,
                Title = e.Title,
                City = e.City,
                Location = e.Location,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                ImageUrl = e.ImageUrl,
                StartDate = e.StartDate,

                MinimumPrice = _context.TicketTypes
                    .Where(t =>
                        t.EventId == e.Id &&
                        t.Capacity >
                        t.ReservedQuantity + t.SoldQuantity)
                    .Select(t => (decimal?)t.Price)
                    .Min(),

                AvailableTickets = _context.TicketTypes
                    .Where(t => t.EventId == e.Id)
                    .Sum(t => (int?)(
                        t.Capacity -
                        t.ReservedQuantity -
                        t.SoldQuantity)) ?? 0
            })
            .ToListAsync(cancellationToken);

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,

                EventCount = c.Events.Count(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDate >= now)
            })
            .ToListAsync(cancellationToken);

        var cities = await publicEvents
            .Select(e => e.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

        var model = new HomeViewModel
        {
            Events = events,
            Categories = categories,
            Cities = cities,
            Search = search,
            City = city,
            CategoryId = categoryId
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}

