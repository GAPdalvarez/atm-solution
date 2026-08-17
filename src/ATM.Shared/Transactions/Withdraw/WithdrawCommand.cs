using ATM.Shared.Transactions.Common;

namespace ATM.Shared.Transactions.Withdraw;

public record WithdrawCommand(int AccountId, decimal Amount) : ICommand<BalanceAfterDto>;
