using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise2;
using Xunit;

namespace ValidationLab.Tests;

public class AccountValidatorTests
{
    private readonly AccountValidator _validator = new(
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "anna",
            "admin"
        });

    [Theory]
    [InlineData("abc")]
    [InlineData("abcdefgh")]
    [InlineData("abcdefg1")]
    [InlineData("Abcdefg1")]
    public void Invalid_Password_Should_Give_Error(string password)
    {
        var account = new Account
        {
            Username = "sara",
            Password = password,
            ConfirmPassword = password
        };

        var result = _validator.TestValidate(account);

        result.ShouldHaveValidationErrorFor(a => a.Password);
    }

    [Fact]
    public void Password_Containing_Username_Should_Give_Error()
    {
        var account = new Account
        {
            Username = "sara",
            Password = "Sara1234!",
            ConfirmPassword = "Sara1234!"
        };

        var result = _validator.TestValidate(account);

        result.ShouldHaveValidationErrorFor(a => a.Password);
    }

    [Fact]
    public void Taken_Username_Should_Give_Error()
    {
        var account = new Account
        {
            Username = "anna"
        };

        var result = _validator.TestValidate(account);

        result.ShouldHaveValidationErrorFor(a => a.Username);
    }

    [Fact]
    public void Different_Passwords_Should_Give_Error()
    {
        var account = new Account
        {
            Username = "sara",
            Password = "Hello123!",
            ConfirmPassword = "Hello456!"
        };

        var result = _validator.TestValidate(account);

        result.ShouldHaveValidationErrorFor(a => a.ConfirmPassword);
    }

    [Fact]
    public void Valid_Account_Should_Have_No_Errors()
    {
        var account = new Account
        {
            Username = "sara",
            Password = "Hello123!",
            ConfirmPassword = "Hello123!"
        };

        var result = _validator.TestValidate(account);

        result.ShouldNotHaveAnyValidationErrors();
    }
}