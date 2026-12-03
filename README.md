# FluentValidation Lab

[![CI](https://github.com/MalahatM/fluentvalidation-lab/actions/workflows/ci.yml/badge.svg)](https://github.com/MalahatM/fluentvalidation-lab/actions/workflows/ci.yml)

A C# and .NET project demonstrating input validation, reusable validation rules, object-oriented programming, and automated testing using FluentValidation and xUnit.

## Technologies

- C#
- .NET
- FluentValidation
- xUnit
- LINQ
- System.Text.Json
- Git and GitHub

## Exercises

| Exercise | What it shows |
|---|---|
| 1. Member registration | Built-in rules, custom messages, Regex |
| 2. Create account | Must, Cascade, comparing properties |
| 3. Swedish personnummer | Luhn algorithm, reusable rule extension |
| 4. Web shop order | Nested objects, collections, conditions |
| 5. Library validation | ValidateAndThrow, inheritance, tests |

## Project Structure

- **ValidationLab.Core** – Models, validators, and business logic.
- **ValidationLab.App** – Console application, user input, menus, and error handling.
- **ValidationLab.Tests** – Automated unit tests using xUnit.

## Exercise 1 – Member Registration

- Swedish mobile phone number validation.
- Swedish postal code validation.
- Custom Swedish error messages.
- Membership types using an enum.
- Conditional validation for student members.
- Individual field validation.

## Exercise 2 – Create Account

- Password complexity requirements.
- Custom validation using Must.
- CascadeMode.Stop.
- Password confirmation.
- Duplicate username validation using HashSet.
- Hidden password input.

## Exercise 3 – Swedish Personal Identity Number

The Luhn algorithm is used to validate the check digit of a Swedish personal identity number.

### How the Luhn Algorithm Works

1. Take the first nine digits.
2. Multiply each digit alternately by 2 and 1.
3. Subtract 9 from products greater than 9.
4. Add the resulting values.
5. Calculate the expected check digit.

### Example

Example number: `370429-7450`

| Digits | 3 | 7 | 0 | 4 | 2 | 9 | 7 | 4 | 5 |
|---|---|---|---|---|---|---|---|---|---|
| Weight | 2 | 1 | 2 | 1 | 2 | 1 | 2 | 1 | 2 |
| Result | 6 | 7 | 0 | 4 | 4 | 9 | 5 | 4 | 1 |

Sum = 40

Check digit = (10 - (40 % 10)) % 10 = 0

The calculated check digit matches the last digit.

Additional features:

- Date validation using DateTime.TryParseExact.
- Support for multiple personnummer formats.
- Reusable Personnummer extension method.
- Validation of the plus-sign format.

## Exercise 4 – Web Shop Order

- Nested object validation using SetValidator.
- Collection validation using RuleForEach.
- Conditional validation for company customers.
- Maximum order value of SEK 50,000.
- Duplicate product detection.
- JSON deserialization and validation.

### JSON Test Files

| File | Purpose |
|---|---|
| valid-order.json | Valid order |
| invalid-order-1.json | Invalid customer and order lines |
| invalid-order-2.json | Duplicate products and excessive order value |

## Exercise 5 – Library Validation

A small library system demonstrating validation within a layered application architecture.

- Book and magazine validation.
- ISBN-13 checksum validation.
- Reusable member validation from Exercise 1.
- Inheritance and generic validators.
- Shared validation rules using Include.
- Duplicate ISBN prevention.
- Maximum of five active book loans per member.
- Borrowing and returning books.
- Exception handling using ValidateAndThrow and ValidationException.

### ISBN-13 Validation

Each digit is multiplied alternately by 1 and 3. The sum of all 13 weighted digits must be divisible by 10.

### Why FluentValidation Is Installed in Core

FluentValidation is installed in ValidationLab.Core because validation belongs to the business logic rather than the user interface.

This keeps validation independent of the console application and allows the same rules to be reused in other applications and unit tests.

The console application is responsible for collecting input and displaying validation errors.

## If Statements vs FluentValidation

| If Statements | FluentValidation |
|---|---|
| Simple for small conditions | Suitable for multiple validation rules |
| Can become difficult to maintain | Keeps validation rules organized |
| May lead to duplicated code | Supports reusable validators |
| No additional dependency | Requires an external NuGet package |
| Easy to understand initially | Requires learning the library syntax |

For simple conditions, if statements can be sufficient. However, FluentValidation makes larger validation systems easier to maintain, reuse, and test.

## Example Console Output

```text
Ogiltigt ISBN-13.
ISBN finns redan i biblioteket.
Ogiltigt publiceringsår.
```

## Automated Testing

| Exercise | Tests |
|---|---:|
| Member registration | 4 |
| Account registration | 8 |
| Personnummer validation | 15 |
| Web shop order | 10 |
| Library validation | 16 |
| **Total** | **53** |

## Getting Started

Clone the repository:

```bash
git clone https://github.com/MalahatM/fluentvalidation-lab.git
cd fluentvalidation-lab
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project ValidationLab.App
```

Run all unit tests:

```bash
dotnet test
```

## Current Limitations

Library records and registered usernames are stored in memory and are not persisted between application restarts. The library system was created specifically for this exercise rather than extending an earlier project.

## Learning Outcomes

- Input validation and business rules
- Object-oriented programming
- Generics and inheritance
- Reusable validation components
- Exception handling
- JSON processing
- Unit testing
- Separation of concerns

## Author

Malahat Mor

.NET System Development Student