using HouseBrokerApplication.Application.DTOs;
using HouseBrokerApplication.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HouseBrokerApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyListingsController : ControllerBase
    {
        private readonly IPropertyListingService _service;

        public PropertyListingsController(
            IPropertyListingService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _service.GetByIdAsync(id, userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetListings([FromQuery] PropertySearchRequest request)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _service.GetListingsAsync(request, currentUserId);

            return Ok(result);
        }

        [Authorize(Roles = "Broker")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateListingDto dto)
        {
            var brokerId =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var id = await _service.CreateAsync(dto, brokerId);

            return Ok(id);
        }

        [Authorize(Roles = "Broker")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateListingDto dto)
        {
            await _service.UpdateAsync(id, dto);

            return NoContent();
        }

        [Authorize(Roles = "Broker")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
    }
}
