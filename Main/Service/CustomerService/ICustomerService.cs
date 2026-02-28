using System.Collections.Generic;
using Solution2.Domain.Entities;

namespace Solution2.Service.CustomerService
{
    public interface ICustomerService
    {
        void Add(Customer customer);
        Customer GetById(string customerId);

        List<Customer> GetAll();
    }
}