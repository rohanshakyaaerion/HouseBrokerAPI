using HouseBrokerApplication.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.Interfaces.Services
{
    public interface IPropertyListingService
    {
        Task<Guid> CreateAsync(CreateListingDto dto, string brokerId);

        Task<ListingResponseDto> GetByIdAsync(Guid id, string currentUserId);

        Task<PaginatedResponse<ListingResponseDto>> GetListingsAsync(PropertySearchRequest request, string currentUserId);

        Task UpdateAsync(Guid id, UpdateListingDto dto);

        Task DeleteAsync(Guid id);
    }
}
