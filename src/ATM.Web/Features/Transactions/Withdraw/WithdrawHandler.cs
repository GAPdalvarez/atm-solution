using ATM.Shared.Transactions;
using ATM.Shared.Transactions.Common;
using ATM.Shared.Transactions.Withdraw;
using ATM.Web.Domain;
using ATM.Web.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Features.Transactions.Withdraw;

public class WithdrawHandler(AppDbContext db) : IRequestHandler<WithdrawCommand, BalanceAfterDto>
{
    public async Task<BalanceAfterDto> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken)
            ?? throw new DomainException($"Account {request.AccountId} not found.");

        if (account.Balance < request.Amount)
            throw new DomainException("Insufficient funds.");

        account.Balance -= request.Amount;

        db.Transactions.Add(new Transaction
        {
            AccountId = account.Id,
            Type = TransactionType.Withdraw,
            Amount = request.Amount,
            TimestampUtc = DateTime.UtcNow,
            BalanceAfter = account.Balance
        });

        return new BalanceAfterDto(account.Id, account.Balance);
    }
}
