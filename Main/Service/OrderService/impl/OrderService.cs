using System;
using System.Collections.Generic;
using System.Linq;
using Solution2.Domain.Entities;
using Solution2.Repository.OrderRepository;
using Solution2.Service.CustomerService;

namespace Solution2.Service.OrderService.impl
{
    public class OrderService : IOrderService
    {
        private IOrderRepository OrderRepository { get; }
        private readonly ICustomerService customerService;

        public OrderService(IOrderRepository orderRepository, ICustomerService customerService)
        {
            OrderRepository = orderRepository;
            this.customerService = customerService;
        }
        public void Add(Order order)
        {
            OrderRepository.Add(order);
        }
        

        public KeyValuePair<string,decimal> BiggestSpender()
        {
            var pair = GetAll().GroupBy(order => order.CustomerId)
                .Select(group => new
                {
                    customerId = group.Key,
                    amountSpent = group.Sum(order => order.GetTotal())
                })
                .OrderByDescending(map => map.amountSpent)
                .FirstOrDefault();
            if (pair?.customerId == null)
            {
                throw new Exception("There are no orders");
            }
            return new KeyValuePair<string, decimal>(customerService.GetById(pair.customerId).Name, pair.amountSpent);
        }

        public Dictionary<string, int> GetPopularProducts()
        {
             return  GetAll().SelectMany(order => order._orderItems)
                .GroupBy(orderItem => orderItem.ProductId)
                .Select(group => new
                {
                    productId = group.Key,
                    quantity = group.Sum(orderItem => orderItem.Quantity)
                })
                .OrderByDescending(pair => pair.quantity)
                .ToDictionary(pair => pair.productId, pair => pair.quantity);
        }

        public IEnumerable<Order> GetAll()
        {
            return OrderRepository.GetAll();
        }

        public Order GetById(string orderId)
        {
            return OrderRepository.GetById(orderId);
        }
    }
}