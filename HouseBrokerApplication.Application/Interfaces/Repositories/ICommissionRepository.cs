using HouseBrokerApplication.Domain.Entities;

namespace HouseBrokerApplication.Application.Interfaces.Repositories
{
    public interface ICommissionRepository
    {
        Task<CommissionSetting> GetCommissionRuleAsync(decimal price);
    }
}
