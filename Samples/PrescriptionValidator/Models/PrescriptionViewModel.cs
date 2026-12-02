using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PrescriptionValidator.Models;

public class PrescriptionViewModel : IValidatableObject
{
    public string? RightSph { get; set; }
    public string? RightCyl { get; set; }
    public string? RightAxis { get; set; }
    public string? LeftSph { get; set; }
    public string? LeftCyl { get; set; }
    public string? LeftAxis { get; set; }
    public bool IsValidated { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        yield return Power(RightSph, "Right SPH", nameof(RightSph));
        yield return Power(RightCyl, "Right CYL", nameof(RightCyl), -10m, 10m);
        yield return Axis(RightAxis, "Right Axis", nameof(RightAxis));
        yield return Power(LeftSph, "Left SPH", nameof(LeftSph));
        yield return Power(LeftCyl, "Left CYL", nameof(LeftCyl), -10m, 10m);
        yield return Axis(LeftAxis, "Left Axis", nameof(LeftAxis));
    }

    private static ValidationResult Power(string? value, string label, string field, decimal min = -20m, decimal max = 20m)
    {
        if (string.IsNullOrWhiteSpace(value)) return new($"{label} is required.", new[] { field });
        if (!decimal.TryParse(value, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)) return new($"{label} must be a number, such as -2.25 or +1.00.", new[] { field });
        if (number < min || number > max) return new($"{label} must be between {min:0.00} and {max:+0.00;-0.00} diopters.", new[] { field });
        if (decimal.Round(number, 2) != number) return new($"{label} can have no more than two decimal places.", new[] { field });
        return ValidationResult.Success!;
    }

    private static ValidationResult Axis(string? value, string label, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return new($"{label} is required.", new[] { field });
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var axis)) return new($"{label} must be a whole number from 0 to 180.", new[] { field });
        if (axis is < 0 or > 180) return new($"{label} must be from 0 to 180 degrees.", new[] { field });
        return ValidationResult.Success!;
    }
}
