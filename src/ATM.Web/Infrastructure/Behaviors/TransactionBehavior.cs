using ATM.Shared;
using ATM.Web.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Infrastructure.Behaviors;

public class TransactionBehavior<TRequest, TResponse>(AppDbContext db)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICommand<TResponse>)
            return await next(cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var response = await next(cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new DomainException("Account was modified by another request. Please retry.");
        }

        await transaction.CommitAsync(cancellationToken);

        return response;
    }
}
