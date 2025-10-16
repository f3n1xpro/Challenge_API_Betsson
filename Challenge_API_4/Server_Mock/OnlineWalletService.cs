using Challenge_API_4.Models;

namespace Challenge_API_4.Server_Mock
{
    public class OnlineWalletService
    {

        private readonly IOnlineWalletClient _client;

        // Constructor for dependency injection
        public OnlineWalletService(IOnlineWalletClient client)
        {
            _client = client;
        }

        // Default constructor for real usage
        public OnlineWalletService() : this(new OnlineWalletClient())
        {
        }

        public async Task<BalanceResponse> GetBalanceAsync()
        {
            return await _client.GetBalanceAsync();
        }

        public async Task<BalanceResponse> DepositAsync(double amount)
        {
            return await _client.DepositAsync(amount);
        }

        public async Task<BalanceResponse> WithdrawAsync(double amount)
        {
            return await _client.WithdrawAsync(amount);
        }
    }
}
