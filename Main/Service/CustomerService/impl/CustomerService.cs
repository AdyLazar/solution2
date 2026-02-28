using System.Collections.Generic;
using Solution2.Domain.Entities;
using Solution2.Repository.CustomerRepository;

namespace Solution2.Service.CustomerService.impl
{
    public class CustomerService : ICustomerService
    {
        private ICustomerRepository CustomerRepository { get; }

        public CustomerService(ICustomerRepository customerRepository)
        {
            CustomerRepository = customerRepository;
        }

        public void Add(Customer customer)
        {
            CustomerRepository.Add(customer);
        }

        public Customer GetById(string customerId)
        {
            return CustomerRepository.GetById(customerId);
        }

        public List<Customer> GetAll()
        {
            return CustomerRepository.GetAll();
        }
    }
}