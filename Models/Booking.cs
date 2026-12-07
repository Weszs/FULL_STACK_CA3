using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public sealed class Booking : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a vehicle.")]
    public int CarId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a location.")]
    public int LocationId { get; set; }

    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.Date < DateTime.Today)
        {
            yield return new ValidationResult(
                "The start date cannot be in the past.",
                [nameof(StartDate)]);
        }

        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "The end date must be after the start date.",
                [nameof(EndDate)]);
        }
    }
}
