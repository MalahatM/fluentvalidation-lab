# FluentValidation Lab

A .NET project demonstrating input validation using
FluentValidation, C#, and xUnit.

## Exercise 3 – Swedish Personal Identity Number

In this exercise, I use the Luhn algorithm to validate Swedish personal identity numbers (personnummer).

### How the Luhn Algorithm Works

1. Remove the hyphen or plus sign.
2. Remove the first two digits if the birth year contains four digits.
3. Multiply the first nine digits alternately by 2 and 1.
4. If the result is greater than 9, subtract 9.
5. Add all the results together.
6. Calculate the check digit using the formula `(10 - (sum % 10)) % 10`.
7. Compare the calculated check digit with the last digit of the personal identity number.

### Example

Test personal identity number: `370429-7450`

| Digit | Multiplication | Result |
|---|---|---|
| 3 | 3 × 2 | 6 |
| 7 | 7 × 1 | 7 |
| 0 | 0 × 2 | 0 |
| 4 | 4 × 1 | 4 |
| 2 | 2 × 2 | 4 |
| 9 | 9 × 1 | 9 |
| 7 | 7 × 2 | 5 |
| 4 | 4 × 1 | 4 |
| 5 | 5 × 2 | 1 |

**Total sum:** 40

**Check digit:** `(10 - (40 % 10)) % 10 = 0`

The calculated check digit matches the last digit, so the number passes the Luhn validation.

### Features

- Personal identity number validation using the Luhn algorithm.
- Support for multiple personal identity number formats.
- Date validation using `DateTime.TryParseExact`.
- Reusable FluentValidation extension method.
- Custom validation error messages.
- 15 xUnit tests covering valid and invalid inputs.

### Privacy

Test personal identity numbers are used instead of real personal identity numbers to protect personal information.