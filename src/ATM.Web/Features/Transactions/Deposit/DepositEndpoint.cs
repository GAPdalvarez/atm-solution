using ATM.Shared.Transactions.Deposit;
using MediatR;

namespace ATM.Web.Features.Transactions.Deposit;

public static class DepositEndpoint
{
    public static void MapDeposit(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/transactions/deposit", async (DepositCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        });
    }
}
