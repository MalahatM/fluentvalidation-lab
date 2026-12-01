using FluentValidation;

namespace ValidationLab.Core.Exercise1;

public class MemberValidator : AbstractValidator<Member>
{
    public MemberValidator()
    {
        RuleFor(m => m.FirstName)
            .NotEmpty()
            .WithMessage("Förnamn måste fyllas i.");

        RuleFor(m => m.LastName)
            .NotEmpty()
            .WithMessage("Efternamn måste fyllas i.");

        RuleFor(m => m.Email)
            .NotEmpty()
            .WithMessage("E-post måste fyllas i.")
            .EmailAddress()
            .WithMessage("Ogiltig e-postadress.");

        RuleFor(m => m.PhoneNumber)
        .NotEmpty()
        .WithMessage("Telefonnummer måste fyllas i.")
        .Matches(@"^(?:07[0-9]-?[0-9]{3} ?[0-9]{2} ?[0-9]{2}|\ +467[0-9][0-9]{7})$")
        .WithMessage("Ogiltigt svenskt mobilnummer.");

        RuleFor(m => m.Age)
            .InclusiveBetween(16, 120)
            .WithMessage("Åldern måste vara mellan 16 och 120.");

        RuleFor(m => m.PostalCode)
            .Matches(@"^[0-9]{3} ?[0-9]{2}$")
            .WithMessage("Ogiltigt postnummer.");
			RuleFor(m => m.MembershipType)
    .IsInEnum()
    .WithMessage("Ogiltig medlemstyp.");
	
	RuleFor(m => m.Age)
    .LessThan(30)
    .When(m => m.MembershipType == MembershipType.Student)
    .WithMessage("Studentmedlemmar måste vara under 30 år.");
    }
}