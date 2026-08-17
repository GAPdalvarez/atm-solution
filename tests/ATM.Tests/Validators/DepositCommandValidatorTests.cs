using ATM.Shared.Transactions.Deposit;
using FluentValidation.TestHelper;
using Xunit;

namespace ATM.Tests.Validators;

public class DepositCommandValidatorTests
{
    private readonly DepositCommandValidator _validator = new();

    [Fact]
    public void Valid_Command_HasNoErrors()
    {
        var result = _validator.TestValidate(new DepositCommand(1, 100m));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void NonPositive_Amount_HasError(decimal amount)
    {
        var result = _validator.TestValidate(new DepositCommand(1, amount));
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void NonPositive_AccountId_HasError()
    {
        var result = _validator.TestValidate(new DepositCommand(0, 100m));
        result.ShouldHaveValidationErrorFor(x => x.AccountId);
    }
}
