namespace Tazkara.Models.Enums
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        Expired
    }

    public enum PaymentStatus
    {
        Pending,
        Successful,
        Failed,
        Refunded
    }

    public enum TicketStatus
    {
        Valid,
        Used,
        Cancelled
    }
}