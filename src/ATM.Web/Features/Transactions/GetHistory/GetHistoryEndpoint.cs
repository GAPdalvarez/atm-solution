using ATM.Shared.Transactions.GetHistory;
using MediatR;

namespace ATM.Web.Features.Transactions.GetHistory;

public static class GetHistoryEndpoint
{
    public static void MapGetHistory(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/accounts/{id:int}/history", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetHistoryQuery(id), ct);
            return Results.Ok(result);
        });
    }
}
