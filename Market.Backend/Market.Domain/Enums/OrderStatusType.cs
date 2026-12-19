using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Enums
{
    public enum OrderStatusType
    {
        Pending = 0,
        Paid = 1,
        Cancelled = 2,
        Refunded = 3
    }
}