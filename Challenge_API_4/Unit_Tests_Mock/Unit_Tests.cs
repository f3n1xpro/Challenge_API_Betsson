using Challenge_API_4.Models;
using Challenge_API_4.Server_Mock;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Challenge_API_4.Unit_Tests_Mock
{
    [TestFixture]
    public class Unit_Tests
    {
        [TestFixture]
        public class OnlineWalletServiceTests
        {
            private Mock<IOnlineWalletClient> _mockClient;
            private OnlineWalletService _walletService;

            [SetUp]
            public void Setup()
            {
                //Setup the mock
                _mockClient = new Mock<IOnlineWalletClient>();
                _walletService = new OnlineWalletService(_mockClient.Object);
            }

            [Test]
            public async Task GetBalanceAsync_ShouldReturnBalance_Success()
            {
                //Setup balance would be 100.50
                var expectedBalance = new BalanceResponse { Amount = 100.50 };
                _mockClient
                    .Setup(x => x.GetBalanceAsync())
                    .ReturnsAsync(expectedBalance);

                //Execute balance
                var result = await _walletService.GetBalanceAsync();

                //Assert that balance is 100.50 and not null
                result.Should().NotBeNull();
                result.Amount.Should().Be(100.50);
                _mockClient.Verify(x => x.GetBalanceAsync(), Times.Once);
            }

            [Test]
            public async Task DepositAsync_ShouldReturnUpdatedBalance_WitValidAmount()
            {
                //Setup deposit of 50 and expected balance would be 150
                var depositAmount = 50.0;
                var expectedBalance = new BalanceResponse { Amount = 150.50 };
                _mockClient
                    .Setup(x => x.DepositAsync(depositAmount))
                    .ReturnsAsync(expectedBalance);

                //Execute deposit of 50
                var result = await _walletService.DepositAsync(depositAmount);

                //Assert that balance is 150 and not null
                result.Should().NotBeNull();
                result.Amount.Should().Be(150.50);
                _mockClient.Verify(x => x.DepositAsync(depositAmount), Times.Once);
            }

            [Test]
            public async Task WithdrawAsync_ShouldReturnUpdatedBalance_WithValidAmount()
            {
                //Setup withdraw of 25 and expected balance would be 75
                var withdrawalAmount = 25.0;
                var expectedBalance = new BalanceResponse { Amount = 75.50 };
                _mockClient
                    .Setup(x => x.WithdrawAsync(withdrawalAmount))
                    .ReturnsAsync(expectedBalance);

                // Execute withdraw of 25
                var result = await _walletService.WithdrawAsync(withdrawalAmount);

                // Assert that balance is 75 and not null
                result.Should().NotBeNull();
                result.Amount.Should().Be(75.50);
                _mockClient.Verify(x => x.WithdrawAsync(withdrawalAmount), Times.Once);
            }

            [Test]
            public async Task GetBalanceAsync_ShouldReturnDefaultBalance_WhenClientReturnsNull()
            {
                //Setup the balance to have 0
                var nullBalance = new BalanceResponse { Amount = 0 };
                _mockClient
                    .Setup(x => x.GetBalanceAsync())
                    .ReturnsAsync(nullBalance);

                // Execute GetBalance
                var result = await _walletService.GetBalanceAsync();

                // Assert that is still 0 and not null
                result.Should().NotBeNull();
                result.Amount.Should().Be(0);
            }

            [Test]
            public async Task DepositAsync_WithZeroAmount_ShouldWorkCorrectly()
            {
                //Setup the balance to have amount 100
                var currentBalance = new BalanceResponse { Amount = 100.0 };
                _mockClient
                    .Setup(x => x.DepositAsync(0))
                    .ReturnsAsync(currentBalance);

                // Execute deposit 0
                var result = await _walletService.DepositAsync(0);

                // Assert that amount of balance is still 100
                result.Should().NotBeNull();
                result.Amount.Should().Be(100.0);
            }

            [Test]
            public async Task WithdrawAsync_WithNegativeAmount()
            {
                //Setup the balance to have amount 100
                var currentBalance = new BalanceResponse { Amount = 100.0 };
                _mockClient
                    .Setup(x => x.WithdrawAsync(-10.0))
                    .ReturnsAsync(currentBalance);

                // Execute withdraw negative 10
                var result = await _walletService.WithdrawAsync(-10.0);

                // Assert that amount of balance is still 100
                result.Should().NotBeNull();
                result.Amount.Should().Be(100.0);
            }
        
        }

    }
}

