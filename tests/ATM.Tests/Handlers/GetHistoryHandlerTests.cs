using ATM.Shared.Transactions.GetHistory;
using ATM.Web.Domain;
using ATM.Web.Features.Transactions.GetHistory;
using FluentAssertions;
using Xunit;

namespace ATM.Tests.Handlers;

public class GetHistoryHandlerTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task Handle_ReturnsTransactionsForAccount_NewestFirst()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 500m);

        using (var db = _fixture.CreateContext())
        {
            db.Transactions.Add(new Transaction
            {
                AccountId = account.Id,
                Type = ATM.Shared.Transactions.TransactionType.Deposit,
                Amount = 100m,
                TimestampUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                BalanceAfter = 600m
            });
            db.Transactions.Add(new Transaction
            {
                AccountId = account.Id,
                Type = ATM.Shared.Transactions.TransactionType.Withdraw,
                Amount = 50m,
                TimestampUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                BalanceAfter = 550m
            });
            await db.SaveChangesAsync();
        }

        using var queryDb = _fixture.CreateContext();
        var handler = new GetHistoryHandler(queryDb);

        var result = await handler.Handle(new GetHistoryQuery(account.Id), CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].Type.Should().Be(ATM.Shared.Transactions.TransactionType.Withdraw);
        result[1].Type.Should().Be(ATM.Shared.Transactions.TransactionType.Deposit);
    }

    public void Dispose() => _fixture.Dispose();
}
