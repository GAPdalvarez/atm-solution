using ATM.Shared.Accounts.GetBalance;
using ATM.Web.Domain;
using ATM.Web.Features.Accounts.GetBalance;
using FluentAssertions;
using Xunit;

namespace ATM.Tests.Handlers;

public class GetBalanceHandlerTests : IDisposable
{
    private readonly SqliteTestFixture _fixture = new();

    [Fact]
    public async Task Handle_ExistingAccount_ReturnsBalance()
    {
        var account = await _fixture.SeedAccountAsync("1001", "Primary", 500m);

        using var db = _fixture.CreateContext();
        var handler = new GetBalanceHandler(db);

        var result = await handler.Handle(new GetBalanceQuery(account.Id), CancellationToken.None);

        result.Should().Be(new BalanceDto(account.Id, "1001", "Primary", 500m));
    }

    [Fact]
    public async Task Handle_UnknownAccount_ThrowsDomainException()
    {
        using var db = _fixture.CreateContext();
        var handler = new GetBalanceHandler(db);

        var act = () => handler.Handle(new GetBalanceQuery(999), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>();
    }

    public void Dispose() => _fixture.Dispose();
}
