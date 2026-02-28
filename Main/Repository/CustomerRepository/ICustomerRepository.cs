using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Repository.CustomerRepository
{
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        List<Customer> GetAll();

        Customer GetById(string customerId);
    }
}