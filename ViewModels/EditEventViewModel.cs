using System.ComponentModel.DataAnnotations;

namespace Tazkara.ViewModels;

public class EditEventViewModel : CreateEventViewModel
{
    [Required]
    public Guid Id { get; set; }
}