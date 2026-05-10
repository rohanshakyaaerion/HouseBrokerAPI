using HouseBrokerApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Domain.Entities
{
    public class PropertyListing
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public PropertyType PropertyType { get; set; }

        public string Location { get; set; }

        public decimal Price { get; set; }

        public decimal CommissionAmount { get; set; }

        public string BrokerId { get; set; }

        public ApplicationUser Broker { get; set; }

        public ICollection<PropertyImage> Images { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
