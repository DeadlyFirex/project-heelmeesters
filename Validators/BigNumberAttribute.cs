using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Validators;

public class BigNumberAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string bigNumber)
        {
            return new ValidationResult("Bignummer is ongeldig.");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(bigNumber, @"^\d{11}$"))
        {
            return new ValidationResult("Bignummer moet uit precies 11 cijfers bestaan.");
        }

        int sum = 0;
        for (int i = 0; i < 11; i++)
        {
            int digit = bigNumber[i] - '0';
            int weight = 10 - i;
            sum += digit * weight;
        }

        if (sum % 11 != 0)
        {
            return new ValidationResult("Bignummer is ongeldig.");
        }

        return ValidationResult.Success;
    }
}
