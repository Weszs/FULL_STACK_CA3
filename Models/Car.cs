using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public sealed class Car
{
    public int Id { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 5)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Make { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Model { get; set; } = string.Empty;

    [Range(1990, 2035)]
    public int Year { get; set; } = DateTime.Today.Year;

    [Range(1, 1000)]
    public decimal DailyRate { get; set; }

    public bool Available { get; set; } = true;

    [Required]
    [StringLength(20)]
    public string FuelType { get; set; } = "Petrol";

    public Car Copy() => (Car)MemberwiseClone();
}
