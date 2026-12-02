
using FluentValidation;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ValidationLab.Core.Exercise3;

public static class SwedishRules
{public static IRuleBuilderOptions<T, string> Personnummer<T>(
    this IRuleBuilder<T, string> rule)
{
    return rule
        .Must(IsValidPersonnummer)
        .WithMessage("Ogiltigt personnummer.");
}
    public static bool IsValidPersonnummer(string pnr)
    {
        if (string.IsNullOrWhiteSpace(pnr))
            return false;

        if (!Regex.IsMatch(pnr,
            @"\A(?:[0-9]{6}[-+]?[0-9]{4}|[0-9]{8}[-+][0-9]{4})\z"))
            return false;

        string digits = pnr.Replace("-", "").Replace("+", "");

        string birthDate;

        if (digits.Length == 12)
        {
            birthDate = digits.Substring(0, 8);
        }
        else
        {
            int year = int.Parse(digits.Substring(0, 2));
            int currentYear = DateTime.Today.Year;

            int fullYear = (currentYear / 100) * 100 + year;

            if (fullYear > currentYear)
                fullYear -= 100;

            birthDate = fullYear.ToString() + digits.Substring(2, 4);

            if (pnr.Contains("+"))
            {
                if (fullYear > currentYear - 100)
                    fullYear -= 100;

                birthDate = fullYear.ToString() + digits.Substring(2, 4);
            }
        }

        if (!DateTime.TryParseExact(
            birthDate,
            "yyyyMMdd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            return false;
        }

        if (date > DateTime.Today)
            return false;

        if (pnr.Contains("+") &&
            date.Year > DateTime.Today.Year - 100)
            return false;

        if (digits.Length == 12)
        {
            digits = digits.Substring(2);
        }

        int sum = 0;

        for (int i = 0; i < 9; i++)
        {
            int digit = digits[i] - '0';

            int product = digit * (i % 2 == 0 ? 2 : 1);

            if (product > 9)
            {
                product = product - 9;
            }

            sum += product;
        }

        int checkDigit = (10 - (sum % 10)) % 10;

        return checkDigit == digits[9] - '0';
    }
}