using HouseBrokerApplication.Application.DTOs;
using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Application.Interfaces.Services;
using HouseBrokerApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace HouseBrokerApplication.Application.Services
{
    public class PropertyListingService : IPropertyListingService
    {
        private readonly IPropertyListingRepository _repository;
        private readonly ICommissionService _commissionService;
        private readonly IMemoryCache _memoryCache;

        private const string CacheStampKey = "ListingsCacheStamp";

        public PropertyListingService(
            IPropertyListingRepository repository,
            ICommissionService commissionService,
            IMemoryCache memoryCache)
        {
            _repository = repository;
            _commissionService = commissionService;
            _memoryCache = memoryCache;
        }

        public async Task<Guid> CreateAsync(
            CreateListingDto dto,
            string brokerId)
        {
            var commission =
                await _commissionService.CalculateCommissionAsync(dto.Price);

            var listing = new PropertyListing
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                PropertyType = dto.PropertyType,
                Location = dto.Location,
                Price = dto.Price,
                CommissionAmount = commission,
                BrokerId = brokerId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(listing);

            // Invalidate cached listings by updating the cache stamp
            _memoryCache.Set(CacheStampKey, Guid.NewGuid().ToString());

            return listing.Id;
        }

        public async Task<ListingResponseDto> GetByIdAsync(
            Guid id,
            string currentUserId)
        {
            var listing = await _repository.GetByIdAsync(id);

            if (listing == null)
                return null;

            return MapToDto(listing, currentUserId);
        }

        public async Task<PaginatedResponse<ListingResponseDto>> GetListingsAsync(PropertySearchRequest request, string currentUserId)
        {
            // Build a cache key based on the request and current cache stamp
            var stamp = _memoryCache.Get<string>(CacheStampKey) ?? string.Empty;
            var cacheKey = $"listings:{stamp}:{request.Location}:{request.PropertyType}:{request.MinPrice}:{request.MaxPrice}:{request.PageNumber}:{request.PageSize}:{request.SortBy}:{request.Descending}:{currentUserId}";

            if (_memoryCache.TryGetValue(cacheKey, out PaginatedResponse<ListingResponseDto> cached))
            {
                return cached;
            }

            var query = _repository.Query();

            // LOCATION FILTER
            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                query = query.Where(x =>
                    x.Location.Contains(request.Location));
            }

            // PROPERTY TYPE FILTER
            if (request.PropertyType.HasValue)
            {
                query = query.Where(x =>
                    x.PropertyType == request.PropertyType.Value);
            }

            // MIN PRICE
            if (request.MinPrice.HasValue)
            {
                query = query.Where(x =>
                    x.Price >= request.MinPrice.Value);
            }

            // MAX PRICE
            if (request.MaxPrice.HasValue)
            {
                query = query.Where(x =>
                    x.Price <= request.MaxPrice.Value);
            }

            // SORTING
            query = request.SortBy?.ToLower() switch
            {
                "price" => request.Descending
                    ? query.OrderByDescending(x => x.Price)
                    : query.OrderBy(x => x.Price),

                "createdat" => request.Descending
                    ? query.OrderByDescending(x => x.CreatedAt)
                    : query.OrderBy(x => x.CreatedAt),

                _ => query.OrderByDescending(x => x.CreatedAt)
            };

            var totalRecords = await query.CountAsync();

            // PAGINATION
            var listings = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var data = listings
                .Select(x => MapToDto(x, currentUserId))
                .ToList();

            var result = new PaginatedResponse<ListingResponseDto>
            {
                Data = data,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalRecords
            };

            // Cache the result for a short duration
            var cacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };

            _memoryCache.Set(cacheKey, result, cacheEntryOptions);

            return result;
        }

        public async Task UpdateAsync(Guid id, UpdateListingDto dto)
        {
            var listing = await _repository.GetByIdAsync(id);

            if (listing == null)
                throw new Exception("Listing not found");

            listing.Title = dto.Title;
            listing.Description = dto.Description;
            listing.PropertyType = dto.PropertyType;
            listing.Location = dto.Location;
            listing.Price = dto.Price;

            listing.CommissionAmount =
                await _commissionService.CalculateCommissionAsync(dto.Price);

            await _repository.UpdateAsync(listing);

            // Invalidate cached listings
            _memoryCache.Set(CacheStampKey, Guid.NewGuid().ToString());
        }

        public async Task DeleteAsync(Guid id)
        {
            var listing = await _repository.GetByIdAsync(id);

            if (listing == null)
                throw new Exception("Listing not found");

            await _repository.DeleteAsync(listing);

            // Invalidate cached listings
            _memoryCache.Set(CacheStampKey, Guid.NewGuid().ToString());
        }

        private ListingResponseDto MapToDto(
            PropertyListing listing,
            string currentUserId)
        {
            return new ListingResponseDto
            {
                Id = listing.Id,
                Title = listing.Title,
                Description = listing.Description,
                PropertyType = listing.PropertyType,
                Location = listing.Location,
                Price = listing.Price,
                CommissionAmount = listing.BrokerId == currentUserId ? listing.CommissionAmount : null
            };
        }
    }
}
