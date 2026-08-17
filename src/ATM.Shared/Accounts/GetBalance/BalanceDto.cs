namespace ATM.Shared.Accounts.GetBalance;

public record BalanceDto(int AccountId, string Number, string DisplayName, decimal Balance);
