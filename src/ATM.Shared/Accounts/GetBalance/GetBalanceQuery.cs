using MediatR;

namespace ATM.Shared.Accounts.GetBalance;

public record GetBalanceQuery(int AccountId) : IRequest<BalanceDto>;
