using System.ComponentModel.DataAnnotations;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public class Event
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public DateTimeOffset CancellationDeadline { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        public EventStatus Status { get; private set; }
            = EventStatus.Draft;

        public DateTimeOffset CreatedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        // Category relationship
        public Guid CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        // Organizer relationship
        public Guid OrganizerId { get; set; }

        public ApplicationUser Organizer { get; set; } = null!;

        public void Publish()
{
    if (Status != EventStatus.Draft)
    {
        throw new InvalidOperationException(
            "Only draft events can be published.");
    }

    if (StartDate <= DateTimeOffset.UtcNow)
    {
        throw new InvalidOperationException(
            "The event must start in the future.");
    }

    if (EndDate <= StartDate)
    {
        throw new InvalidOperationException(
            "The end date must be after the start date.");
    }

    if (Capacity <= 0)
    {
        throw new InvalidOperationException(
            "The event capacity must be positive.");
    }

    if (CancellationDeadline > StartDate)
    {
        throw new InvalidOperationException(
            "Invalid cancellation deadline.");
    }

    Status = EventStatus.Published;
}
    }

    
}