using System;
using System.Collections.Generic;
using System.Linq;
using Solution2.Domain.Strategies;

namespace Solution2.Domain.Entities
{
    public class Order
    {
        public string orderId { get; private set; }
        public  HashSet<OrderItem> _orderItems { get; }
        private IDiscountStrategy DiscountStrategy { get; set; }
        
        public string CustomerId { get; set; } = string.Empty;


        public Order(string orderId, string customerId, HashSet<OrderItem> orderItems, IDiscountStrategy iDiscountStrategy)
        {
            this.orderId = orderId;
            CustomerId = customerId;
            _orderItems = orderItems;
            DiscountStrategy = iDiscountStrategy;
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            _orderItems.Add(orderItem);
        }

        public decimal GetTotal()
        {
            var total = _orderItems.Sum(orderItem => orderItem.UnitPrice * orderItem.Quantity);
            return DiscountStrategy.ApplyDiscount(total);
        }

        public override bool Equals(object obj)
        {
            if (obj is Order order)
            {
                return order.orderId.Equals(orderId);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(orderId);
        }

        public override string ToString()
        {
            return "Order: " + orderId + " with total: " + GetTotal();
        }
    }
}