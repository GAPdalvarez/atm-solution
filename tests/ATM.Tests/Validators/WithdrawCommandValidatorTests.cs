using ATM.Shared.Transactions.Withdraw;
using FluentValidation.TestHelper;
using Xunit;

namespace ATM.Tests.Validators;

public class WithdrawCommandValidatorTests
{
    private readonly WithdrawCommandValidator _validator = new();

    [Fact]
    public void Valid_Command_HasNoErrors()
    {
        var result = _validator.TestValidate(new WithdrawCommand(1, 100m));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void NonPositive_Amount_HasError(decimal amount)
    {
        var result = _validator.TestValidate(new WithdrawCommand(1, amount));
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }
}
