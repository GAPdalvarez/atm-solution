using ATM.Shared.Transactions.Transfer;
using FluentValidation.TestHelper;
using Xunit;

namespace ATM.Tests.Validators;

public class TransferCommandValidatorTests
{
    private readonly TransferCommandValidator _validator = new();

    [Fact]
    public void Valid_Command_HasNoErrors()
    {
        var result = _validator.TestValidate(new TransferCommand(1, 2, 100m));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SameSourceAndDestination_HasError()
    {
        var result = _validator.TestValidate(new TransferCommand(1, 1, 100m));
        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void NonPositive_Amount_HasError(decimal amount)
    {
        var result = _validator.TestValidate(new TransferCommand(1, 2, amount));
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }
}
