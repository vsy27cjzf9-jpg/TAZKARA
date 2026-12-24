
using System.ComponentModel.DataAnnotations;

namespace Tazkara.ViewModels;

public class CreateReservationViewModel
{
    [Required]
    public Guid EventId { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(20)]
    public List<ReservationItemViewModel> Items { get; set; }
        = new();
}

public class ReservationItemViewModel
{
    [Required]
    public Guid TicketTypeId { get; set; }

    [Range(1, 6, ErrorMessage =
        "Vous pouvez réserver entre 1 et 6 billets par type.")]
    public int Quantity { get; set; }
}
