using FluentAssertions;
using HouseBrokerApplication.Application.DTOs;
using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Application.Interfaces.Services;
using HouseBrokerApplication.Application.Services;
using HouseBrokerApplication.Domain.Entities;
using HouseBrokerApplication.Domain.Enums;
using Microsoft.Extensions.Caching.Memory;
using MockQueryable;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HouseBrokerApplication.UnitTests.Services
{
    public class PropertyListingServiceTests
    {
        private readonly Mock<IPropertyListingRepository> _repositoryMock;

        private readonly Mock<ICommissionService> _commissionServiceMock;

        private readonly IMemoryCache _memoryCache;

        private readonly PropertyListingService _service;

        public PropertyListingServiceTests()
        {
            _repositoryMock = new Mock<IPropertyListingRepository>();

            _commissionServiceMock = new Mock<ICommissionService>();

            _memoryCache = new MemoryCache(
            new MemoryCacheOptions());

            _service = new PropertyListingService(_repositoryMock.Object, _commissionServiceMock.Object, _memoryCache);
        }

        [Fact]
        public async Task CreateAsync_SetsCommissionAndSaves()
        {
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<PropertyListing>())).Returns(Task.CompletedTask).Verifiable();

            _commissionServiceMock.Setup(c => c.CalculateCommissionAsync(1500m)).ReturnsAsync(75m);

            var dto = new CreateListingDto
            {
                Title = "Test",
                Description = "Desc",
                PropertyType = PropertyType.House,
                Location = "Loc",
                Price = 1500m
            };

            var brokerId = "broker-1";

            var id = await _service.CreateAsync(dto, brokerId);

            _repositoryMock.Verify(r => r.AddAsync(It.Is<PropertyListing>(p => p.Id == id && p.CommissionAmount == 75m && p.BrokerId == brokerId)), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((PropertyListing)null);

            var res = await _service.GetByIdAsync(Guid.NewGuid(), "user");

            Assert.Null(res);
        }

        [Fact]
        public async Task GetByIdAsync_MapsCommissionHiddenForNonBroker()
        {
            var listing = new PropertyListing
            {
                Id = Guid.NewGuid(),
                Title = "T",
                Description = "D",
                PropertyType = PropertyType.Apartment,
                Location = "L",
                Price = 2000m,
                CommissionAmount = 100m,
                BrokerId = "broker-1"
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(listing.Id)).ReturnsAsync(listing);

            var dto = await _service.GetByIdAsync(listing.Id, currentUserId: "other-user");

            Assert.NotNull(dto);
            Assert.Null(dto.CommissionAmount);
        }

        [Fact]
        public async Task GetListingsAsync_ShouldReturnPaginatedListings()
        {
            // Arrange

            var currentUserId = "broker-1";

            var listings = new List<PropertyListing>
            {
                new PropertyListing
                {
                    Id = Guid.NewGuid(),
                    Title = "Luxury Apartment",
                    Location = "Kathmandu",
                    PropertyType = PropertyType.Apartment,
                    Price = 8000000,
                    BrokerId = currentUserId,
                    CommissionAmount = 140000,
                    CreatedAt = DateTime.UtcNow.AddDays(1)
                },

                new PropertyListing
                {
                    Id = Guid.NewGuid(),
                    Title = "Modern Villa",
                    Location = "Pokhara",
                    PropertyType = PropertyType.Apartment,
                    Price = 20000000,
                    BrokerId = "another-broker",
                    CommissionAmount = 300000,
                    CreatedAt = DateTime.UtcNow
                }
            };

            var mockQueryable =
                listings.BuildMock();

            _repositoryMock
                .Setup(x => x.Query())
                .Returns(mockQueryable);

            var request = new PropertySearchRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            // Act

            var result =
                await _service.GetListingsAsync(
                    request,
                    currentUserId);

            // Assert

            result.Should().NotBeNull();

            result.Data.Should().HaveCount(2);

            result.TotalRecords.Should().Be(2);

            result.PageNumber.Should().Be(1);

            result.PageSize.Should().Be(10);

            // Verify first listing commission visible
            result.Data.First().CommissionAmount
                .Should().Be(140000);

            // Verify second listing commission hidden
            result.Data.Last().CommissionAmount
                .Should().BeNull();
        }

        [Fact]
        public async Task UpdateAsync_Throws_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((PropertyListing)null);

            await Assert.ThrowsAsync<Exception>(() => _service.UpdateAsync(Guid.NewGuid(), new UpdateListingDto()));
        }

        [Fact]
        public async Task DeleteAsync_Throws_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((PropertyListing)null);

            await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(Guid.NewGuid()));
        }
    }
}
