using System;

namespace LogisticsSystem
{
    // 1. Enum: عشان نحدد حالة الطلب بدل ما نكتبها Text وممكن نغلط في الحروف
    public enum OrderStatus
    {
        Pending,
        Shipped,
        Delivered
    }

    // Product implementation moved to Models.cs to demonstrate encapsulation, inheritance and polymorphism.
}