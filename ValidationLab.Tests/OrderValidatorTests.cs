using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise4;
using Xunit;

namespace ValidationLab.Tests;

public class OrderValidatorTests
{
    private readonly OrderValidator _validator = new();

    private Order CreateValidOrder()
    {
        return new Order
        {
            Customer = new Customer
            {
                Name = "Anna Svensson",
                Email = "anna@example.com",
                IsCompany = false,

                Address = new Address
                {
                    Street = "Testgatan 10",
                    City = "Göteborg",
                    PostalCode = "41296"
                }
            },

            Lines = new List<OrderLine>
            {
                new OrderLine
                {
                    ProductName = "Laptop",
                    Quantity = 1,
                    UnitPrice = 12000
                }
            }
        };
    }

    [Fact]
    public void Valid_Order_Should_Have_No_Errors()
    {
        var order = CreateValidOrder();

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_OrderLines_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Lines.Clear();

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(o => o.Lines);
    }

    [Fact]
    public void Invalid_Quantity_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Lines[0].Quantity = 0;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[0].Quantity");
    }

    [Fact]
    public void Negative_Price_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Lines[0].UnitPrice = -100;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[0].UnitPrice");
    }

    [Fact]
    public void Invalid_Email_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Customer.Email = "anna";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Customer.Email");
    }

    [Fact]
    public void Invalid_PostalCode_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Customer.Address.PostalCode = "123";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Customer.Address.PostalCode");
    }

    [Fact]
    public void Company_Without_Details_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Customer.IsCompany = true;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Customer.CompanyName");

        result.ShouldHaveValidationErrorFor(
            "Customer.OrgNumber");
    }

    [Fact]
    public void Order_Over_50000_Should_Give_Error()
    {
        var order = CreateValidOrder();
        order.Lines[0].UnitPrice = 50001;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor("")
            .WithErrorMessage(
                "Orderns totalbelopp får inte överstiga 50 000 kr.");
    }

    [Fact]
    public void Order_Exactly_50000_Should_Be_Valid()
    {
        var order = CreateValidOrder();
        order.Lines[0].UnitPrice = 50000;

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Duplicate_Products_Should_Give_Error()
    {
        var order = CreateValidOrder();

        order.Lines.Add(new OrderLine
        {
            ProductName = "Laptop",
            Quantity = 1,
            UnitPrice = 12000
        });

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(o => o.Lines)
            .WithErrorMessage(
                "Samma produkt får inte förekomma på flera rader.");
    }
}