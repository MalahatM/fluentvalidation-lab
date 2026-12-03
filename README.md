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

## Exercise 4 – Web Shop Order

This exercise demonstrates how to validate a complete web shop order using FluentValidation, nested objects, collections, and conditional validation rules.

### Features

- Separate models and validators for Order, Customer, Address, and OrderLine.
- Nested object validation using `SetValidator`.
- Collection validation using `RuleForEach`.
- Conditional validation for company customers using `When`.
- Custom Swedish validation error messages.
- Clear error messages with order line numbers.
- Maximum order value of 50,000 SEK.
- Duplicate product detection using LINQ.
- JSON deserialization using `System.Text.Json`.
- Exception handling using `try-catch-finally`.

### JSON Test Files

| File | Description |
|---|---|
| `valid-order.json` | A valid order with a total value of 13,000 SEK. |
| `invalid-order-1.json` | Invalid customer, address, and product information. |
| `invalid-order-2.json` | Exceeds the maximum order value and contains duplicate products. |

### Unit Testing

The exercise includes 10 xUnit tests covering valid orders, nested validation, conditional rules, invalid quantities and prices, duplicate products, and order value limits.

All 10 tests passed successfully.