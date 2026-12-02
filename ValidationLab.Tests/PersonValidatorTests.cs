using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise3;
using Xunit;

namespace ValidationLab.Tests;

public class PersonValidatorTests
{
    private readonly PersonValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("abc123")]
    [InlineData("12345")]
    [InlineData("123456-1234")]
    [InlineData("ABCDEF-1234")]
    public void Invalid_Personnummer_Should_Give_Error(string pnr)
    {
        var person = new Person
        {
            Pnr = pnr
        };

        var result = _validator.TestValidate(person);

        result.ShouldHaveValidationErrorFor(p => p.Pnr);
    }

    [Theory]
    [InlineData("370429-7450")]
    [InlineData("391010-8020")]
    public void Valid_Personnummer_Should_Have_No_Errors(string pnr)
    {
        var person = new Person
        {
            Pnr = pnr
        };

        var result = _validator.TestValidate(person);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Wrong_CheckDigit_Should_Give_Error()
    {
        var person = new Person
        {
            Pnr = "370429-7451"
        };

        var result = _validator.TestValidate(person);

        result.ShouldHaveValidationErrorFor(p => p.Pnr);
    }

    [Theory]
    [InlineData("19370429-7450")]
    [InlineData("3704297450")]
    [InlineData("370429+7450")]
    public void Different_Formats_Should_Be_Valid(string pnr)
    {
        var person = new Person
        {
            Pnr = pnr
        };

        var result = _validator.TestValidate(person);

        result.ShouldNotHaveAnyValidationErrors();
    }
[Theory]
[InlineData("900231-1232")]
[InlineData("901310-1234")]
[InlineData("230229-1238")]
    public void Invalid_Date_Should_Give_Error(string pnr)
    {
        var person = new Person
        {
            Pnr = pnr
        };

        var result = _validator.TestValidate(person);

        result.ShouldHaveValidationErrorFor(p => p.Pnr);
    }
}