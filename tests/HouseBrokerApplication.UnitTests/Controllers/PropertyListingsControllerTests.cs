using HouseBrokerApplication.API.Controllers;
using HouseBrokerApplication.Application.DTOs;
using HouseBrokerApplication.Application.Interfaces.Services;
using HouseBrokerApplication.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace HouseBrokerApplication.UnitTests.Controllers
{
    public class PropertyListingsControllerTests
    {
        private readonly Mock<IPropertyListingService> _serviceMock;

        private readonly PropertyListingsController _controller;

        public PropertyListingsControllerTests()
        {
            _serviceMock = new Mock<IPropertyListingService>();

            _controller = new PropertyListingsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenServiceReturnsNull()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<string>())).ReturnsAsync((ListingResponseDto)null);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "test-user")
                    }))
                }
            };

            var result = await _controller.GetById(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenServiceReturns()
        {
            var dto = new ListingResponseDto { Id = Guid.NewGuid(), Title = "T" };
            _serviceMock.Setup(s => s.GetByIdAsync(dto.Id, It.IsAny<string>())).ReturnsAsync(dto);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "test-user")
                    }))
                }
            };

            var result = await _controller.GetById(dto.Id) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(dto, result.Value);
        }

        [Fact]
        public async Task Create_ReturnsOkWithId()
        {
            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<CreateListingDto>(), It.IsAny<string>())).ReturnsAsync(Guid.NewGuid());

            // Simulate user identity
            _controller.ControllerContext = new ControllerContext();
            _controller.ControllerContext.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "broker-1") }));

            var createDto = new CreateListingDto { Title = "T", PropertyType = PropertyType.Apartment, Location = "L", Price = 2000 };

            var result = await _controller.Create(createDto) as OkObjectResult;

            Assert.NotNull(result);
        }
    }
}
