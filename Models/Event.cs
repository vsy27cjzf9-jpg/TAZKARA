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
    }
}