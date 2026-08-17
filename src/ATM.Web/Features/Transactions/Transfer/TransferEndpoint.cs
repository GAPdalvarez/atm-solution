using ATM.Shared.Transactions.Transfer;
using MediatR;

namespace ATM.Web.Features.Transactions.Transfer;

public static class TransferEndpoint
{
    public static void MapTransfer(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/transactions/transfer", async (TransferCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        });
    }
}
