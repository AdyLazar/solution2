using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Repository.OrderRepository
{
    public interface IOrderRepository
    {
        void Add(Order order);
        List<Order> GetAll();
        Order GetById(string orderId);
    }
}

