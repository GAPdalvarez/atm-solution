using ATM.Shared.Transactions;
using ATM.Shared.Transactions.Transfer;
using ATM.Web.Domain;
using ATM.Web.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Features.Transactions.Transfer;

public class TransferHandler(AppDbContext db) : IRequestHandler<TransferCommand, TransferResultDto>
{
    public async Task<TransferResultDto> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        var accounts = await db.Accounts
            .Where(a => a.Id == request.FromAccountId || a.Id == request.ToAccountId)
            .ToListAsync(cancellationToken);

        var fromAccount = accounts.FirstOrDefault(a => a.Id == request.FromAccountId)
            ?? throw new DomainException($"Account {request.FromAccountId} not found.");

        var toAccount = accounts.FirstOrDefault(a => a.Id == request.ToAccountId)
            ?? throw new DomainException($"Account {request.ToAccountId} not found.");

        if (fromAccount.Balance < request.Amount)
            throw new DomainException("Insufficient funds.");

        fromAccount.Balance -= request.Amount;
        toAccount.Balance += request.Amount;

        var timestamp = DateTime.UtcNow;

        db.Transactions.Add(new Transaction
        {
            AccountId = fromAccount.Id,
            Type = TransactionType.TransferOut,
            Amount = request.Amount,
            TimestampUtc = timestamp,
            BalanceAfter = fromAccount.Balance,
            RelatedAccountId = toAccount.Id
        });

        db.Transactions.Add(new Transaction
        {
            AccountId = toAccount.Id,
            Type = TransactionType.TransferIn,
            Amount = request.Amount,
            TimestampUtc = timestamp,
            BalanceAfter = toAccount.Balance,
            RelatedAccountId = fromAccount.Id
        });

        return new TransferResultDto(fromAccount.Id, fromAccount.Balance, toAccount.Id, toAccount.Balance);
    }
}
