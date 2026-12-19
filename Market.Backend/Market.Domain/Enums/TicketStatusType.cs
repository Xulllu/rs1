using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Enums
{
    public enum TicketStatusType
    {
        Active = 0,
        Used = 1,
        Cancelled = 2,
        Refunded = 3
    }
}