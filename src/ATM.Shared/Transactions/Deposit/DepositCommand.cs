using ATM.Shared.Transactions.Common;

namespace ATM.Shared.Transactions.Deposit;

public record DepositCommand(int AccountId, decimal Amount) : ICommand<BalanceAfterDto>;
