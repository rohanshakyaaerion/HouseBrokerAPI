using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Domain.Entities;
using HouseBrokerApplication.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HouseBrokerApplication.Infrastructure.Repositories
{
    public class CommissionRepository : ICommissionRepository
    {
        private readonly AppDbContext _context;

        public CommissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CommissionSetting> GetCommissionRuleAsync(
            decimal price)
        {
            return await _context.CommissionSettings
                .FirstOrDefaultAsync(x =>
                    price >= x.MinPrice &&
                    (x.MaxPrice == null || price <= x.MaxPrice));
        }
    }
}
