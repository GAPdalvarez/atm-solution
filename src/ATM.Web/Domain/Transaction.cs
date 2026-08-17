using ATM.Shared.Transactions;

namespace ATM.Web.Domain;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime TimestampUtc { get; set; }
    public decimal BalanceAfter { get; set; }
    public int? RelatedAccountId { get; set; }
}
