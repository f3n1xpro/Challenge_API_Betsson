using Challenge_API_4.Models;
using FluentAssertions;
using NUnit.Framework;
using NUnit.Framework.Internal;
using RestSharp;
using System.Net;
using static Challenge_API_4.Base_Test.Base_Test;

namespace Challenge_API_4.Tests
{
    public class API_Tests : BaseTest
    {

        [Test]
        public async Task Get_Balance()

        {
            //Execute to get the current balance
            await GetBalance();
           
        }

        [Test]
        public async Task Deposit_ValidAmount_greather_than_zero()
        {
            //Execute the Deposit amount 100,5
            await Deposit(100.50);
        }

        [Test]
        public async Task Withdraw_ValidAmount_greather_than_zero()
        {
            //Execute the Withdraw amount 100,5
            await Withdraw(100.50);

        }

        [Test]
        public async Task Deposit_ZeroAmount()
        {
            //Execute the Deposit amount 0
            await Deposit(0);

        }

        [Test]
        public async Task Withdraw_ZeroAmount()
        {
            //Execute the withdraw amount 0
            await Withdraw(0);
        }


        [Test]
        public async Task Deposit_NegativeAmount()
        {
            //Execute an invalid deposit 
            Func<Task> act = async () => await Deposit(-10.0);

            //Assert that it throws an BadRequest
            await act.Should().ThrowAsync<HttpRequestException>()
                .WithMessage("*BadRequest*"); // Check that the exception message contains BadRequest
        }

        [Test]
        public async Task Withdraw_NegativeAmount()
        {
            //Execute an invalid Withdraw 
            Func<Task> act = async () => await Withdraw(-10.0);

            //Assert that it throws an BadRequest
            await act.Should().ThrowAsync<HttpRequestException>()
                .WithMessage("*BadRequest*"); // Check that the exception message contains BadRequest
        }

        [Test]
        [TestCase(10.5)]
        [TestCase(100.0)]
        [TestCase(0.01)]
        public async Task Deposit_DifferentAmounts(double amount)
        {
            //Execute several desposit with differents amounts
            await Deposit(amount);
        }


        [Test]
        public async Task MultipleOperations_deposit_withdraw()
        {
            //Execute several desposit and withdraw  with differents amounts
            var initialBalance = await GetBalance();
            var balance_when_deposit = await Deposit(100.0);
            var balance_when_Withdraw = await Withdraw(30.0);
            var balance_when_Withdraw2 = await Withdraw(30.0);
            var balance_when_deposit2 = await Deposit(5.0);

            //Setup the deposit and withdraw
            //var initialBalanceRequest = new RestRequest("/onlinewallet/balance", Method.Get);
            var depositRequest = new DepositRequest { Amount = 100.0 };
            var withdrawRequest = new WithdrawalRequest { Amount = 30.0 };

            balance_when_deposit.Amount.Equals(initialBalance.Amount + 100.0);
            balance_when_Withdraw.Amount.Equals(initialBalance.Amount - 30.0);
            balance_when_Withdraw2.Amount.Equals(initialBalance.Amount - 30.0);
            balance_when_deposit2.Amount.Equals(initialBalance.Amount + 100.0);

        }

        [Test]
        [Order(1)]
        public async Task CompleteWorkflow()
        {

            //Test a complete deposit/withdraw/Balance workflow
            await Deposit(200.0);
            await Withdraw(75.5);

            //Check final balance
            await GetBalance();

        }


        [Test]
        [Timeout(5000)] // 5 second timeout
        public async Task API_GetBalance_Timeout_test()
        {
            //Execute GetBalance with timeout on 5 seconds
            await GetBalance();

        }

        [Test]
        [Timeout(5000)] // 5 second timeout
        public async Task API_Deposit_Timeout_test()
        {
            //Execute Deposit with timeout on 5 seconds
            await Deposit(10.0);

        }

        [Test]
        [Timeout(5000)] // 5 second timeout
        public async Task API_Withdraw_Timeout_test()
        {
            //Execute Withdraw with timeout on 5 seconds
            await Withdraw(10.0);

        }

    }
}
