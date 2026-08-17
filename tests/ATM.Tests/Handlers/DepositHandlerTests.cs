using ATM.Shared.Transactions.Deposit;
using ATM.Web.Domain;
using ATM.Web.Features.Transactions.Deposit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ATM.Tests.Handlers;

public class DepositHandlerTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task Handle_IncreasesBalance_AndRecordsTransaction()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 500m);

        using var db = _fixture.CreateContext();
        var handler = new DepositHandler(db);

        var result = await handler.Handle(new DepositCommand(account.Id, 100m), CancellationToken.None);
        await db.SaveChangesAsync();

        result.Balance.Should().Be(600m);

        using var verifyDb = _fixture.CreateContext();
        var updated = await verifyDb.Accounts.SingleAsync(a => a.Id == account.Id);
        updated.Balance.Should().Be(600m);

        var transaction = await verifyDb.Transactions.SingleAsync(t => t.AccountId == account.Id);
        transaction.Type.Should().Be(ATM.Shared.Transactions.TransactionType.Deposit);
        transaction.Amount.Should().Be(100m);
        transaction.BalanceAfter.Should().Be(600m);
    }

    [Fact]
    public async Task Handle_UnknownAccount_ThrowsDomainException()
    {
        using var db = _fixture.CreateContext();
        var handler = new DepositHandler(db);

        var act = () => handler.Handle(new DepositCommand(999, 50m), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>();
    }

    public void Dispose() => _fixture.Dispose();
}
