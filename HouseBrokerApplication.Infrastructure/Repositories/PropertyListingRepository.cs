using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Domain.Entities;
using HouseBrokerApplication.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HouseBrokerApplication.Infrastructure.Repositories
{
    public class PropertyListingRepository : IPropertyListingRepository
    {
        private readonly AppDbContext _context;

        public PropertyListingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PropertyListing listing)
        {
            await _context.PropertyListings.AddAsync(listing);

            await _context.SaveChangesAsync();
        }

        public async Task<PropertyListing> GetByIdAsync(Guid id)
        {
            return await _context.PropertyListings
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<PropertyListing>> GetAllAsync()
        {
            return await _context.PropertyListings
                .ToListAsync();
        }

        public async Task UpdateAsync(PropertyListing listing)
        {
            _context.PropertyListings.Update(listing);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PropertyListing listing)
        {
            _context.PropertyListings.Remove(listing);

            await _context.SaveChangesAsync();
        }

        public IQueryable<PropertyListing> Query()
        {
            return _context.PropertyListings.Include(x => x.Images).AsQueryable();
        }
    }
}