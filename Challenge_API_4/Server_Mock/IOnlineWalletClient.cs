using Challenge_API_4.Models;
using System.Threading.Tasks;
using RestSharp;
using FluentAssertions;
using NUnit.Framework;

namespace Challenge_API_4.Server_Mock
{
    public interface IOnlineWalletClient
    {
        Task<BalanceResponse> GetBalanceAsync();
        Task<BalanceResponse> DepositAsync(double amount);
        Task<BalanceResponse> WithdrawAsync(double amount);
    }
}
