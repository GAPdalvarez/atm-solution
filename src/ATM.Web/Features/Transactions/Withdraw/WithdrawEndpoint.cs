using ATM.Shared.Transactions.Withdraw;
using MediatR;

namespace ATM.Web.Features.Transactions.Withdraw;

public static class WithdrawEndpoint
{
    public static void MapWithdraw(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/transactions/withdraw", async (WithdrawCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        });
    }
}
