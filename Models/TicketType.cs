using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Tazkara.Models
{
    public class TicketType
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Precision(12, 2)]
        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public int ReservedQuantity { get; private set; }

        public int SoldQuantity { get; private set; }

        [NotMapped]
        public int AvailableQuantity =>
            Capacity - ReservedQuantity - SoldQuantity;

        public Guid EventId { get; set; }

        public Event Event { get; set; } = null!;
    }
}