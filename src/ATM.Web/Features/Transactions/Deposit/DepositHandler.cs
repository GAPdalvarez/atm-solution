using ATM.Shared.Transactions;
using ATM.Shared.Transactions.Common;
using ATM.Shared.Transactions.Deposit;
using ATM.Web.Domain;
using ATM.Web.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Features.Transactions.Deposit;

public class DepositHandler(AppDbContext db) : IRequestHandler<DepositCommand, BalanceAfterDto>
{
    public async Task<BalanceAfterDto> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken)
            ?? throw new DomainException($"Account {request.AccountId} not found.");

        account.Balance += request.Amount;

        db.Transactions.Add(new Transaction
        {
            AccountId = account.Id,
            Type = TransactionType.Deposit,
            Amount = request.Amount,
            TimestampUtc = DateTime.UtcNow,
            BalanceAfter = account.Balance
        });

        return new BalanceAfterDto(account.Id, account.Balance);
    }
}
