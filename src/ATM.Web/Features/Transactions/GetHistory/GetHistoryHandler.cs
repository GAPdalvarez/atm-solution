using ATM.Shared.Transactions.GetHistory;
using ATM.Web.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Features.Transactions.GetHistory;

public class GetHistoryHandler(AppDbContext db) : IRequestHandler<GetHistoryQuery, IReadOnlyList<TransactionHistoryDto>>
{
    public async Task<IReadOnlyList<TransactionHistoryDto>> Handle(GetHistoryQuery request, CancellationToken cancellationToken)
    {
        return await db.Transactions.AsNoTracking()
            .Where(t => t.AccountId == request.AccountId)
            .OrderByDescending(t => t.TimestampUtc)
            .ThenByDescending(t => t.Id)
            .Select(t => new TransactionHistoryDto(
                t.Id, t.Type, t.Amount, t.TimestampUtc, t.BalanceAfter, t.RelatedAccountId))
            .ToListAsync(cancellationToken);
    }
}
