using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Repository.OrderRepository.Impl
{
    public class OrderRepo : IOrderRepository
    {
        private List<Order> _orders;

        public OrderRepo(List<Order> orders)
        {
            _orders = orders;
        }
        
        public void Add(Order order)
        {
            if (_orders.Contains(order))
            {
                return;
            }
            _orders.Add(order);
        }

        


        public List<Order> GetAll()
        {
            return _orders;
        }

        public Order GetById(string orderId)
        {
            return _orders.Find(order => order.orderId.Equals(orderId));
        }
    }
}