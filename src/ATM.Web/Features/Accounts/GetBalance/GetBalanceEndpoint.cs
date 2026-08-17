using ATM.Shared.Accounts.GetBalance;
using MediatR;

namespace ATM.Web.Features.Accounts.GetBalance;

public static class GetBalanceEndpoint
{
    public static void MapGetBalance(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/accounts/{id:int}/balance", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetBalanceQuery(id), ct);
            return Results.Ok(result);
        });
    }
}
