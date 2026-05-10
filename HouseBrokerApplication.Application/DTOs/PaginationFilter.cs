using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.DTOs
{
    public class PaginationFilter
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
