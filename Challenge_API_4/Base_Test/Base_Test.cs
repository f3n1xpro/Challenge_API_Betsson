using Challenge_API_4.Models;
using System.Threading.Tasks;
using RestSharp;
using FluentAssertions;
using NUnit.Framework;
using System.Net;

namespace Challenge_API_4.Base_Test
{
    public class Base_Test
    {
        [TestFixture]
        public abstract class BaseTest
        {
            protected RestClient Client { get; private set; }
            protected const string BaseUrl = "http://localhost:32769"; 

            [SetUp]
            public virtual void Setup()
            {
                //Setup the restclient options with the timeout
                var options = new RestClientOptions(BaseUrl)
                {
                    ThrowOnAnyError = true,
                    Timeout = TimeSpan.FromSeconds(30)  // 30 seconds
                };
                Client = new RestClient(options);
            }

            [TearDown]
            public virtual void TearDown()
            {

                //We then dispose the client
                Client?.Dispose();
            }

            protected async Task<BalanceResponse> GetBalance()
            {

                //Setup the GetBalance Method
                var request = new RestRequest("/onlinewallet/balance", Method.Get);
                var response = await Client.ExecuteAsync<BalanceResponse>(request);
                response.Data.Should().NotBeNull();
                response.Data.Amount.Should().BeGreaterThanOrEqualTo(0);
                Console.WriteLine($"""
		        ----------------
		        Current Balance: {response.Data.Amount}
		        """);
                return response.Data;
            }

            protected async Task<BalanceResponse> Deposit(double amount)
            {

                //Setup the Deposit Method
                var request = new RestRequest("/onlinewallet/deposit", Method.Post);
                request.AddJsonBody(new DepositRequest { Amount = amount });
                var response = await Client.ExecuteAsync<BalanceResponse>(request);

                // If response is not successful, throw exception or return null
                if (!response.IsSuccessful)
                {
                    throw new HttpRequestException($"Deposit failed with status code: {response.StatusCode}. Response: {response.Content}");
                }

                response.Data.Should().NotBeNull();
                response.Data.Amount.Should().BeGreaterThanOrEqualTo(0);
                Console.WriteLine($"""
		        ----------------
		        Balance after deposit: {response.Data.Amount}
		        """);
                return response.Data;
            }

            protected async Task<BalanceResponse> Withdraw(double amount)
            {

                //Setup the Withdraw Method
                var request = new RestRequest("/onlinewallet/withdraw", Method.Post);
                request.AddJsonBody(new WithdrawalRequest { Amount = amount });
                var response = await Client.ExecuteAsync<BalanceResponse>(request);
                response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
                response.Data.Should().NotBeNull();
                response.Data.Amount.Should().BeGreaterThanOrEqualTo(0);
                Console.WriteLine($"""
		        ----------------
		        Balance after Withdraw: {response.Data.Amount}
		        """);
                return response.Data;
            }
        }
    }
}