using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise1;
using Xunit;

namespace ValidationLab.Tests;

public class MemberValidatorTests
{
    private readonly MemberValidator _validator = new();

    [Fact]
    public void Empty_FirstName_Should_Give_Error()
    {
        var member = new Member { FirstName = "" };

        var result = _validator.TestValidate(member);

        result.ShouldHaveValidationErrorFor(m => m.FirstName);
    }

    [Fact]
    public void Invalid_Email_Should_Give_Error()
    {
        var member = new Member { Email = "anna" };

        var result = _validator.TestValidate(member);

        result.ShouldHaveValidationErrorFor(m => m.Email);
    }

    [Fact]
    public void Student_Over_30_Should_Give_Error()
    {
        var member = new Member
        {
            Age = 35,
            MembershipType = MembershipType.Student
        };

        var result = _validator.TestValidate(member);

        result.ShouldHaveValidationErrorFor(m => m.Age);
    }

    [Fact]
    public void Valid_Member_Should_Have_No_Errors()
    {
        var member = new Member
        {
            FirstName = "Anna",
            LastName = "Svensson",
            Email = "anna@example.com",
            PhoneNumber = "0701234567",
            PostalCode = "41296",
            Age = 25,
            MembershipType = MembershipType.Student
        };

        var result = _validator.TestValidate(member);

        result.ShouldNotHaveAnyValidationErrors();
    }
}