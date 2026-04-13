using System;
using LogisticsSystem;

namespace LogisticsSystem
{
    public class Order
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string VehiclePlate { get; set; }
        public double Distance { get; set; }
        public double Cost { get; set; }
        public OrderStatus Status { get; set; }

        public Order(int orderId, int productId, string vehiclePlate, double distance, double cost, OrderStatus status)
        {
            OrderID = orderId;
            ProductID = productId;
            VehiclePlate = vehiclePlate;
            Distance = distance;
            Cost = cost;
            Status = status;
        }
    }
}
