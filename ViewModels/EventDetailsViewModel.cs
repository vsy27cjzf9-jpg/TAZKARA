
namespace Tazkara.ViewModels;

public class EventDetailsViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string OrganizerName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public DateTimeOffset StartDate { get; set; }

    public DateTimeOffset EndDate { get; set; }

    public DateTimeOffset CancellationDeadline { get; set; }

    public int Capacity { get; set; }

    public List<TicketTypeViewModel> TicketTypes { get; set; }
        = new();

    public int AvailableTickets =>
        TicketTypes.Sum(t => t.AvailableQuantity);

    public bool IsSoldOut =>
        AvailableTickets <= 0;

    public decimal? MinimumPrice =>
        TicketTypes
            .Where(t => t.AvailableQuantity > 0)
            .Select(t => (decimal?)t.Price)
            .Min();

    public bool CanReserve =>
        StartDate > DateTimeOffset.UtcNow &&
        !IsSoldOut;

    public bool CanCancel =>
        DateTimeOffset.UtcNow < CancellationDeadline;
}

public class TicketTypeViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Capacity { get; set; }

    public int AvailableQuantity { get; set; }

    public bool IsSoldOut =>
        AvailableQuantity <= 0;
}
