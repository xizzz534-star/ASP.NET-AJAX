using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.Validation;

/// <summary>Если дата указана, она должна быть в будущем.</summary>
[AttributeUsage(AttributeTargets.Property)]
public class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute() : base("The {0} field must be a date in the future.") { }

    public override bool IsValid(object? value) =>
        value is null || (value is DateTime dt && dt.ToUniversalTime() > DateTime.UtcNow);
}
