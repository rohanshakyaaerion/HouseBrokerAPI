using HouseBrokerApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.Interfaces.Repositories
{
    public interface IPropertyListingRepository
    {
        Task AddAsync(PropertyListing listing);

        Task<PropertyListing> GetByIdAsync(Guid id);

        Task<IEnumerable<PropertyListing>> GetAllAsync();

        Task UpdateAsync(PropertyListing listing);

        Task DeleteAsync(PropertyListing listing);

        IQueryable<PropertyListing> Query();
    }
}
