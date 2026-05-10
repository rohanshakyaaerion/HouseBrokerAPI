using Moq;
using Xunit;
using System.Threading.Tasks;
using HouseBrokerApplication.Application.Services;
using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Domain.Entities;

namespace HouseBrokerApplication.UnitTests.Services
{
    public class CommissionServiceTests
    {
        private readonly Mock<ICommissionRepository> _repositoryMock;

        private readonly CommissionService _service;

        public CommissionServiceTests()
        {
            _repositoryMock = new Mock<ICommissionRepository>();
            _service = new CommissionService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CalculateCommissionAsync_ReturnsZero_WhenNoRule()
        {
            _repositoryMock.Setup(r => r.GetCommissionRuleAsync(It.IsAny<decimal>()))
                .ReturnsAsync((CommissionSetting)null);

            var result = await _service.CalculateCommissionAsync(1000m);

            Assert.Equal(0m, result);
        }

        [Fact]
        public async Task CalculateCommissionAsync_ComputesPercentage_WhenRulePresent()
        {
            _repositoryMock.Setup(r => r.GetCommissionRuleAsync(2000m))
                .ReturnsAsync(new CommissionSetting { Percentage = 5 });

            var result = await _service.CalculateCommissionAsync(2000m);

            Assert.Equal(100m, result);
        }
    }
}
