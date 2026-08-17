using ATM.Shared.Accounts.GetBalance;
using ATM.Web.Domain;
using ATM.Web.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Features.Accounts.GetBalance;

public class GetBalanceHandler(AppDbContext db) : IRequestHandler<GetBalanceQuery, BalanceDto>
{
    public async Task<BalanceDto> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken)
            ?? throw new DomainException($"Account {request.AccountId} not found.");

        return new BalanceDto(account.Id, account.Number, account.DisplayName, account.Balance);
    }
}
