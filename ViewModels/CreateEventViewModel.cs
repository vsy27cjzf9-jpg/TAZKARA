using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tazkara.ViewModels;

public class CreateEventViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(200, MinimumLength = 3)]
    [Display(Name = "Titre de l'événement")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    [StringLength(5000, MinimumLength = 10)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le lieu est obligatoire.")]
    [StringLength(200)]
    [Display(Name = "Lieu")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Ville")]
    public string City { get; set; } = string.Empty;

    [StringLength(2048)]
    [Display(Name = "URL de l'image")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    [Display(Name = "Catégorie")]
    public Guid? CategoryId { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    [Display(Name = "Date et heure de début")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    [Display(Name = "Date et heure de fin")]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "La date limite est obligatoire.")]
    [Display(Name = "Date limite d'annulation")]
    public DateTime? CancellationDeadline { get; set; }

    [Range(1, 1000000,
        ErrorMessage = "La capacité doit être comprise entre 1 et 1 000 000.")]
    [Display(Name = "Capacité maximale")]
    public int Capacity { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (CategoryId == Guid.Empty)
        {
            yield return new ValidationResult(
                "Veuillez sélectionner une catégorie valide.",
                new[] { nameof(CategoryId) });
        }

        if (StartDate.HasValue &&
            EndDate.HasValue &&
            EndDate.Value <= StartDate.Value)
        {
            yield return new ValidationResult(
                "La date de fin doit être postérieure à la date de début.",
                new[] { nameof(EndDate) });
        }

        if (CancellationDeadline.HasValue &&
            StartDate.HasValue &&
            CancellationDeadline.Value > StartDate.Value)
        {
            yield return new ValidationResult(
                "La date limite d'annulation ne peut pas dépasser la date de début.",
                new[] { nameof(CancellationDeadline) });
        }

        if (!string.IsNullOrWhiteSpace(ImageUrl))
        {
            if (!Uri.TryCreate(
                    ImageUrl,
                    UriKind.Absolute,
                    out var uri)
                || uri.Scheme != Uri.UriSchemeHttps
                || !uri.Host.Equals(
                    "images.unsplash.com",
                    StringComparison.OrdinalIgnoreCase)
                || !string.IsNullOrEmpty(uri.UserInfo)
                || !uri.IsDefaultPort)
            {
                yield return new ValidationResult(
                    "Seules les images HTTPS provenant de images.unsplash.com sont autorisées.",
                    new[] { nameof(ImageUrl) });
            }
        }
    }
}