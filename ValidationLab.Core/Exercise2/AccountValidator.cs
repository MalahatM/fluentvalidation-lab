using FluentValidation;

namespace ValidationLab.Core.Exercise2;

public class AccountValidator : AbstractValidator<Account>
{
    public AccountValidator(HashSet<string> takenUsernames)
    {
       RuleFor(a => a.Username)
    .NotEmpty()
    .WithMessage("Användarnamn måste fyllas i.")
    .Must(username => !takenUsernames.Contains(username))
    .WithMessage("Användarnamnet är redan upptaget.");

        RuleFor(a => a.Password)

            // Stoppar vid första felet så att användaren
            // får ett felmeddelande i taget.
            .Cascade(CascadeMode.Stop)

            .Must(p => p.Length >= 8)
            .WithMessage("Lösenordet måste innehålla minst 8 tecken.")

            .Must(p => p.Any(char.IsDigit))
            .WithMessage("Lösenordet måste innehålla minst en siffra.")

            .Must(p => p.Any(char.IsUpper))
            .WithMessage("Lösenordet måste innehålla minst en stor bokstav.")

            .Must(p => p.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
.WithMessage("Lösenordet måste innehålla minst ett specialtecken.")

.Must((account, password) =>
    !password.Contains(account.Username,
        StringComparison.OrdinalIgnoreCase))
.WithMessage("Lösenordet får inte innehålla användarnamnet.");

RuleFor(a => a.ConfirmPassword)
    .Equal(a => a.Password)
    .WithMessage("Lösenorden matchar inte.");
	}}