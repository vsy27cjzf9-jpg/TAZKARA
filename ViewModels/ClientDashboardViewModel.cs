


using Tazkara.Models.Enums;

namespace Tazkara.ViewModels;

public class ClientDashboardViewModel
{
    public string ClientName { get; set; } = string.Empty;

    public int TotalReservations { get; set; }

    public int ConfirmedReservations { get; set; }

    public int PendingReservations { get; set; }

    public int TotalTickets { get; set; }

    public int ValidTickets { get; set; }

    public decimal TotalSpent { get; set; }

    public List<ClientReservationViewModel> Reservations
        { get; set; } = new();

    public List<ClientTicketViewModel> Tickets
        { get; set; } = new();
}

public class ClientReservationViewModel
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public DateTimeOffset EventDate { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public ReservationStatus Status { get; set; }

    public decimal TotalAmount { get; set; }

    public int TicketQuantity { get; set; }

    public Guid? PaymentId { get; set; }

    public bool CanPay { get; set; }
}

public class ClientTicketViewModel
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string TicketType { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public DateTimeOffset EventDate { get; set; }

    public DateTimeOffset IssuedAt { get; set; }

    public decimal Price { get; set; }

    public TicketStatus Status { get; set; }

    public bool CanDownload { get; set; }
}

