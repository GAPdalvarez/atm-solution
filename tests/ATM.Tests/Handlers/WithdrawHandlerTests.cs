using ATM.Shared.Transactions.Withdraw;
using ATM.Web.Domain;
using ATM.Web.Features.Transactions.Withdraw;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ATM.Tests.Handlers;

public class WithdrawHandlerTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task Handle_SufficientFunds_DecreasesBalance()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 500m);

        using var db = _fixture.CreateContext();
        var handler = new WithdrawHandler(db);

        var result = await handler.Handle(new WithdrawCommand(account.Id, 200m), CancellationToken.None);
        await db.SaveChangesAsync();

        result.Balance.Should().Be(300m);

        using var verifyDb = _fixture.CreateContext();
        var transaction = await verifyDb.Transactions.SingleAsync(t => t.AccountId == account.Id);
        transaction.Type.Should().Be(ATM.Shared.Transactions.TransactionType.Withdraw);
        transaction.BalanceAfter.Should().Be(300m);
    }

    [Fact]
    public async Task Handle_InsufficientFunds_ThrowsDomainException_AndDoesNotChangeBalance()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 100m);

        using var db = _fixture.CreateContext();
        var handler = new WithdrawHandler(db);

        var act = () => handler.Handle(new WithdrawCommand(account.Id, 200m), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("Insufficient funds.");

        using var verifyDb = _fixture.CreateContext();
        var unchanged = await verifyDb.Accounts.SingleAsync(a => a.Id == account.Id);
        unchanged.Balance.Should().Be(100m);
    }

    public void Dispose() => _fixture.Dispose();
}
