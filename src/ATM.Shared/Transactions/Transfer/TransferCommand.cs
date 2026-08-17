namespace ATM.Shared.Transactions.Transfer;

public record TransferCommand(int FromAccountId, int ToAccountId, decimal Amount) : ICommand<TransferResultDto>;

public record TransferResultDto(int FromAccountId, decimal FromBalance, int ToAccountId, decimal ToBalance);
