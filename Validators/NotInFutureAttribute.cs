using System;
using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Validators;

public class NotInFutureAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date)
        {
            if (date.Date > DateTime.Today)
            {
                return new ValidationResult(
                    ErrorMessage ?? "Date cannot be in the future."
                );
            }
        }

        return ValidationResult.Success;
    }
}
