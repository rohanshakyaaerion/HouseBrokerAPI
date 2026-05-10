using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Domain.Entities
{
    public class CommissionSetting
    {
        public Guid Id { get; set; }

        public decimal MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public decimal Percentage { get; set; }
    }
}
