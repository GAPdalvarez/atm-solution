using System.Net.Http.Json;
using ATM.Shared.Accounts.GetBalance;
using ATM.Shared.Transactions.Common;
using ATM.Shared.Transactions.Deposit;
using ATM.Shared.Transactions.GetHistory;
using ATM.Shared.Transactions.Transfer;
using ATM.Shared.Transactions.Withdraw;

namespace ATM.Web.Client.Services;

public class AtmApiClient(HttpClient http)
{
    public async Task<BalanceDto> GetBalanceAsync(int accountId, CancellationToken ct = default)
    {
        var result = await http.GetFromJsonAsync<BalanceDto>($"/api/accounts/{accountId}/balance", ct);
        return result ?? throw new InvalidOperationException("Empty response from balance endpoint.");
    }

    public async Task<IReadOnlyList<TransactionHistoryDto>> GetHistoryAsync(int accountId, CancellationToken ct = default)
    {
        var result = await http.GetFromJsonAsync<List<TransactionHistoryDto>>($"/api/accounts/{accountId}/history", ct);
        return result ?? [];
    }

    public async Task<ApiResult<BalanceAfterDto>> DepositAsync(DepositCommand command, CancellationToken ct = default)
        => await SendAsync<BalanceAfterDto>("/api/transactions/deposit", command, ct);

    public async Task<ApiResult<BalanceAfterDto>> WithdrawAsync(WithdrawCommand command, CancellationToken ct = default)
        => await SendAsync<BalanceAfterDto>("/api/transactions/withdraw", command, ct);

    public async Task<ApiResult<TransferResultDto>> TransferAsync(TransferCommand command, CancellationToken ct = default)
        => await SendAsync<TransferResultDto>("/api/transactions/transfer", command, ct);

    private async Task<ApiResult<TResponse>> SendAsync<TResponse>(string url, object command, CancellationToken ct)
    {
        var response = await http.PostAsJsonAsync(url, command, ct);

        if (response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadFromJsonAsync<TResponse>(ct);
            return ApiResult<TResponse>.Success(body!);
        }

        var error = await response.Content.ReadAsStringAsync(ct);
        return ApiResult<TResponse>.Failure(string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase ?? "Request failed." : error);
    }
}

public record ApiResult<T>(bool IsSuccess, T? Value, string? Error)
{
    public static ApiResult<T> Success(T value) => new(true, value, null);
    public static ApiResult<T> Failure(string error) => new(false, default, error);
}
