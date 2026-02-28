using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Service.OrderService
{
    public interface IOrderService
    {
        void Add(Order order);
        KeyValuePair<string, decimal> BiggestSpender();

        Dictionary<string, int> GetPopularProducts();
        IEnumerable<Order> GetAll();
        Order GetById(string orderId);
    }
}