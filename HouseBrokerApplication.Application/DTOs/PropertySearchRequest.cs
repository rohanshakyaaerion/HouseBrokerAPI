using HouseBrokerApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.DTOs
{
    public class PropertySearchRequest
    {
        public string? Location { get; set; }

        public PropertyType? PropertyType { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; }

        public bool Descending { get; set; } = true;
    }
}
