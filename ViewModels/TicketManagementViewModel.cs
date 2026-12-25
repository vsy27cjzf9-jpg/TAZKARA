using System.ComponentModel.DataAnnotations;

namespace Tazkara.ViewModels;

public class TicketManagementViewModel
{
    public Guid EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public int EventCapacity { get; set; }

    public bool CanManageTickets { get; set; }

    public List<TicketTypeItemViewModel> TicketTypes { get; set; }
        = new();

    public int AllocatedCapacity =>
        TicketTypes.Sum(t => t.Capacity);

    public int RemainingCapacity =>
        EventCapacity - AllocatedCapacity;

    public int TotalSold =>
        TicketTypes.Sum(t => t.SoldQuantity);

    public int TotalReserved =>
        TicketTypes.Sum(t => t.ReservedQuantity);

    public decimal PotentialRevenue =>
        TicketTypes.Sum(t => t.Price * t.Capacity);
}


public class TicketTypeItemViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Capacity { get; set; }

    public int SoldQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int AvailableQuantity =>
        Capacity - SoldQuantity - ReservedQuantity;

    public decimal PotentialRevenue =>
        Price * Capacity;
}


public class CreateTicketTypeViewModel
{
    [Required]
    public Guid EventId { get; set; }

    [Required(ErrorMessage = "Le nom du billet est obligatoire.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Type de billet")]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000",
        ErrorMessage = "Le prix doit être compris entre 0 et 1 000 000 DH.")]
    [Display(Name = "Prix unitaire (DH)")]
    public decimal Price { get; set; }

    [Range(1, 1000000,
        ErrorMessage = "La quantité doit être comprise entre 1 et 1 000 000.")]
    [Display(Name = "Quantité")]
    public int Capacity { get; set; }
}


public class EditTicketTypeViewModel : CreateTicketTypeViewModel
{
    [Required]
    public Guid Id { get; set; }
}