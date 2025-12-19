using System.ComponentModel.DataAnnotations;

public class BigNumberAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string bigNumber)
        {
            return new ValidationResult("Bignummer is ongeldig.");
        }

        // 1️⃣ Alleen cijfers + exact 11
        if (!System.Text.RegularExpressions.Regex.IsMatch(bigNumber, @"^\d{11}$"))
        {
            return new ValidationResult("Bignummer moet uit precies 11 cijfers bestaan.");
        }

        // 2️⃣ 11-proef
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
