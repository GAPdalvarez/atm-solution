using ATM.Shared.Transactions.Withdraw;
using ATM.Web.Domain;
using ATM.Web.Features.Transactions.Withdraw;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ATM.Tests.Handlers;

public class ConcurrencyTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task ConcurrentWithdrawals_SecondSaveFails_InsteadOfSilentlyOverwriting()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 100m);

        using var db1 = _fixture.CreateContext();
        using var db2 = _fixture.CreateContext();

        var handler1 = new WithdrawHandler(db1);
        var handler2 = new WithdrawHandler(db2);

        // Both handlers load the account (same RowVersion) before either commits.
        await handler1.Handle(new WithdrawCommand(account.Id, 60m), CancellationToken.None);
        await handler2.Handle(new WithdrawCommand(account.Id, 60m), CancellationToken.None);

        await db1.SaveChangesAsync();

        var act = () => db2.SaveChangesAsync();

        await act.Should().ThrowAsync<DbUpdateConcurrencyException>();

        using var verifyDb = _fixture.CreateContext();
        var finalBalance = (await verifyDb.Accounts.SingleAsync(a => a.Id == account.Id)).Balance;
        finalBalance.Should().Be(40m, "only the first withdrawal should have been persisted");
    }

    public void Dispose() => _fixture.Dispose();
}
