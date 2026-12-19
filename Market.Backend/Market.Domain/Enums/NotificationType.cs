using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Enums
{
    public enum NotificationType
    {
        OrderConfirmed = 0,
        EventReminder = 1,
        EventCancelled = 2,
        RefundProcessed = 3,
        System = 4
    }
}