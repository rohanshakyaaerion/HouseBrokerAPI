using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.Interfaces.Services
{
    public interface ICommissionService
    {
        Task<decimal> CalculateCommissionAsync(decimal price);
    }
}
