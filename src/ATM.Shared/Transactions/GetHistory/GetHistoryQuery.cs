using MediatR;

namespace ATM.Shared.Transactions.GetHistory;

public record GetHistoryQuery(int AccountId) : IRequest<IReadOnlyList<TransactionHistoryDto>>;
