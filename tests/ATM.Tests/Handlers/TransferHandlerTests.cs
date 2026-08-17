using ATM.Shared.Transactions.Transfer;
using ATM.Web.Domain;
using ATM.Web.Features.Transactions.Transfer;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ATM.Tests.Handlers;

public class TransferHandlerTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task Handle_MovesFunds_AndRecordsBothSides()
    {
        var from = await _fixture.SeedAccountAsync("1001", "Primary", 500m);
        var to = await _fixture.SeedAccountAsync("1002", "Savings", 5000m);

        using var db = _fixture.CreateContext();
        var handler = new TransferHandler(db);

        var result = await handler.Handle(new TransferCommand(from.Id, to.Id, 150m), CancellationToken.None);
        await db.SaveChangesAsync();

        result.FromBalance.Should().Be(350m);
        result.ToBalance.Should().Be(5150m);

        using var verifyDb = _fixture.CreateContext();
        var outTx = await verifyDb.Transactions.SingleAsync(t => t.AccountId == from.Id);
        outTx.Type.Should().Be(ATM.Shared.Transactions.TransactionType.TransferOut);
        outTx.RelatedAccountId.Should().Be(to.Id);

        var inTx = await verifyDb.Transactions.SingleAsync(t => t.AccountId == to.Id);
        inTx.Type.Should().Be(ATM.Shared.Transactions.TransactionType.TransferIn);
        inTx.RelatedAccountId.Should().Be(from.Id);
    }

    [Fact]
    public async Task Handle_InsufficientFunds_ThrowsDomainException_AndLeavesBothBalancesUnchanged()
    {
        var from = await _fixture.SeedAccountAsync("1001", "Primary", 50m);
        var to = await _fixture.SeedAccountAsync("1002", "Savings", 5000m);

        using var db = _fixture.CreateContext();
        var handler = new TransferHandler(db);

        var act = () => handler.Handle(new TransferCommand(from.Id, to.Id, 100m), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("Insufficient funds.");

        using var verifyDb = _fixture.CreateContext();
        (await verifyDb.Accounts.SingleAsync(a => a.Id == from.Id)).Balance.Should().Be(50m);
        (await verifyDb.Accounts.SingleAsync(a => a.Id == to.Id)).Balance.Should().Be(5000m);
    }

    public void Dispose() => _fixture.Dispose();
}
