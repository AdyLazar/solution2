using System;
using System.Collections.Generic;
using Solution2.Domain.Entities;
using Solution2.Domain.Strategies.impl;
using Solution2.Repository.CustomerRepository.impl;
using Solution2.Repository.OrderRepository.Impl;
using Solution2.Service.CustomerService;
using Solution2.Service.CustomerService.impl;
using Solution2.Service.OrderService;
using Solution2.Service.OrderService.impl;

namespace Solution2
{
    class Program
    {
        private static void Main(string[] args)
        {
            var customerService = new CustomerService(new CustomerRepository(new List<Customer>()));
            var orderService = new OrderService(new OrderRepo(new List<Order>()), customerService);
            SeedData(customerService, orderService);
            Console.WriteLine("Menu");
            var isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("1. Show customers");
                Console.WriteLine("2. Show the customer that spent the most money");
                Console.WriteLine("3. Find the total of one order by id");
                Console.WriteLine("4. List popular products with quantity");
                Console.WriteLine("0. Exit");

                var option = Console.ReadLine();
                switch (option)
                {
                    case "1":
                        customerService.GetAll().ForEach(customer => Console.Write(customer + " //"));
                        Console.WriteLine();
                        break;
                    case "2":
                        try
                        {
                            var pair = orderService.BiggestSpender();
                            Console.WriteLine("The customer that spent the most is: " + pair.Key + " with the amount " + pair.Value);
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine("no orders recorded");
                        }
                        break;
                    case "3":
                        Console.WriteLine("Please introduce an order id:");
                        var id = Console.ReadLine();
                        if (!int.TryParse(id, out var orderId))
                        {
                            Console.WriteLine("Please introduce a number id");
                            break;
                        }
                        var order = orderService.GetById(id);
                        if (order == null)
                        {
                            Console.WriteLine("There is no such order");
                        }
                        else
                        {
                            Console.WriteLine("The order with id " + id + " has the total: " + order.GetTotal());
                        }
                        break;
                    case "4":
                        Console.WriteLine("The most popular products are as follows:");
                        var dictionary = orderService.GetPopularProducts();
                        if (dictionary == null)
                        {
                            Console.WriteLine("No products were bought");
                            break;
                        }
                        foreach (var pair in dictionary)
                        {
                            Console.WriteLine("Product id: " + pair.Key + " with " + pair.Value + " items sold");
                        }
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("This is not a valid option");
                        break;
                }
            }
        }

        private static void SeedData(ICustomerService customerService, IOrderService orderService)
        {
            var customer1 = new Customer("1", "Alex");
            var customer2 = new Customer("2", "Ana");
            var customer3 = new Customer("3", "Sergiu");
            customerService.Add(customer1);
            customerService.Add(customer2);
            customerService.Add(customer3);

            var orderItem1 = new OrderItem("1", 1, "1", 800m);
            var orderItem2 = new OrderItem("2", 2, "2", 400m);
            var orderItem3 = new OrderItem("3", 2, "2", 400m);
            var orderItem4 = new OrderItem("4", 1, "3", 450m);
            var orderItem5 = new OrderItem("5", 1, "2", 400m);

            var order2 = new Order("1", "2", new HashSet<OrderItem> { orderItem3, orderItem5 }, new DiscountStrategyOver500());
            var order1 = new Order("2", "1", new HashSet<OrderItem> { orderItem1, orderItem2 }, new DiscountStrategyOver500());
            var order3 = new Order("3", "3", new HashSet<OrderItem> { orderItem4 }, new DiscountStrategyOver500());

            orderService.Add(order1);
            orderService.Add(order2);
            orderService.Add(order3);
        }
    }
}