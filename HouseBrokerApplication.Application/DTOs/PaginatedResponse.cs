using System;
using System.Collections.Generic;
using System.Text;

namespace HouseBrokerApplication.Application.DTOs
{
    public class PaginatedResponse<T>
    {
        public IEnumerable<T> Data { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecords { get; set; }
    }
}
