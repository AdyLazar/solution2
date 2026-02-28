using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Repository.CustomerRepository.impl
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers;

        public CustomerRepository(List<Customer> customers)
        {
            _customers = customers;
        }
        public void Add(Customer customer)
        {
            _customers.Add(customer);
        }

        public List<Customer> GetAll()
        {
            return _customers;
        }

        public Customer GetById(string customerId)
        {
            return _customers.Find(customer => customer.CustomerId.Equals(customerId));
        }
    }
}