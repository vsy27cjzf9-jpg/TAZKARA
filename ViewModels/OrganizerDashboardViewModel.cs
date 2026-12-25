using Tazkara.Models.Enums;

namespace Tazkara.ViewModels;

public class OrganizerDashboardViewModel
{
    public string OrganizerName { get; set; } = string.Empty;

    // Event statistics
    public int TotalEvents { get; set; }
    public int PublishedEvents { get; set; }
    public int DraftEvents { get; set; }
    public int CancelledEvents { get; set; }
    public int CompletedEvents { get; set; }

    // Ticket statistics
    public int TotalCapacity { get; set; }
    public int TotalTicketsSold { get; set; }
    public int TotalTicketsReserved { get; set; }
    public int TotalTicketsAvailable { get; set; }

    // Financial statistics
    public decimal TotalRevenue { get; set; }

    public double OccupancyRate =>
        TotalCapacity > 0
            ? Math.Round(
                (double)TotalTicketsSold / TotalCapacity * 100, 2)
            : 0;

    // Organizer's events
    public List<OrganizerEventViewModel> Events { get; set; } = new();
}

public class OrganizerEventViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public EventStatus Status { get; set; }

    public int Capacity { get; set; }
    public int TicketsSold { get; set; }
    public int TicketsReserved { get; set; }
    public int TicketsAvailable { get; set; }

    public decimal Revenue { get; set; }

    public double OccupancyRate =>
        Capacity > 0
            ? Math.Round((double)TicketsSold / Capacity * 100, 2)
            : 0;

    public bool CanEdit { get; set; }
    public bool CanPublish { get; set; }
    public bool CanCancel { get; set; }
}