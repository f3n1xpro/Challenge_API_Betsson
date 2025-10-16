using Challenge_API_4.Models;
using RestSharp;

namespace Challenge_API_4.Server_Mock
{
    public class OnlineWalletClient : IOnlineWalletClient
    {
        private readonly RestClient _client;
        private const string BaseUrl = "http://localhost:32769";

        public OnlineWalletClient()
        {
            _client = new RestClient(BaseUrl);
        }

        public async Task<BalanceResponse> GetBalanceAsync()
        {
            var request = new RestRequest("/onlinewallet/balance", Method.Get);
            var response = await _client.ExecuteAsync<BalanceResponse>(request);
            return response.Data ?? new BalanceResponse();
        }

        public async Task<BalanceResponse> DepositAsync(double amount)
        {
            var request = new RestRequest("/onlinewallet/deposit", Method.Post);
            request.AddJsonBody(new DepositRequest { Amount = amount });
            var response = await _client.ExecuteAsync<BalanceResponse>(request);
            return response.Data ?? new BalanceResponse();
        }

        public async Task<BalanceResponse> WithdrawAsync(double amount)
        {
            var request = new RestRequest("/onlinewallet/withdraw", Method.Post);
            request.AddJsonBody(new WithdrawalRequest { Amount = amount });
            var response = await _client.ExecuteAsync<BalanceResponse>(request);
            return response.Data ?? new BalanceResponse();
        }

    }
}
