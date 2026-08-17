using ATM.Shared.Transactions;

namespace ATM.Shared.Transactions.GetHistory;

public record TransactionHistoryDto(
    int Id,
    TransactionType Type,
    decimal Amount,
    DateTime TimestampUtc,
    decimal BalanceAfter,
    int? RelatedAccountId);
