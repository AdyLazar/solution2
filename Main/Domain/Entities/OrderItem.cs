using System;

namespace Solution2.Domain.Entities
{
    public class OrderItem
    {
        public string OrderItemId { get; private set;}
        public string ProductId { get; private set; }
        
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public OrderItem(string orderItemId, int quantity, string productId, decimal unitPrice)
        {
            OrderItemId = orderItemId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            ProductId = productId;
        }

        public override bool Equals(object obj)
        {
            if (obj is OrderItem orderItem)
            {
                return OrderItemId.Equals(orderItem.OrderItemId);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrderItemId);
        }
    }
}