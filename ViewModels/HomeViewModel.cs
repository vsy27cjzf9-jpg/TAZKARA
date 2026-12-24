
namespace Tazkara.ViewModels;

public class HomeViewModel
{
    public List<EventCardViewModel> Events { get; set; }
        = new();

    public List<CategoryViewModel> Categories { get; set; }
        = new();

    public List<string> Cities { get; set; }
        = new();

    public string? Search { get; set; }

    public string? City { get; set; }

    public Guid? CategoryId { get; set; }
}

public class EventCardViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public Guid CategoryId { get; set; }

    public string? ImageUrl { get; set; }

    public DateTimeOffset StartDate { get; set; }

    public decimal? MinimumPrice { get; set; }

    public int AvailableTickets { get; set; }

    public bool IsSoldOut => AvailableTickets <= 0;
}

public class CategoryViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int EventCount { get; set; }
}
