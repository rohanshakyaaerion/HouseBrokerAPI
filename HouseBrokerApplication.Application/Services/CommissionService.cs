using HouseBrokerApplication.Application.Interfaces.Repositories;
using HouseBrokerApplication.Application.Interfaces.Services;

namespace HouseBrokerApplication.Application.Services
{
    public class CommissionService : ICommissionService
    {
        private readonly ICommissionRepository _repository;

        public CommissionService(
            ICommissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<decimal> CalculateCommissionAsync(decimal price)
        {
            var rule =
                await _repository.GetCommissionRuleAsync(price);

            if (rule == null)
                return 0;

            return price * (rule.Percentage / 100);
        }
    }
}
