using System;

namespace Solution2.Domain.Entities
{
    public class Customer
    {
        public  string CustomerId { get; private set; }
        public string Name { get; }
        
        
        public Customer(string customerId, string name)
        {
            CustomerId = customerId;
            Name = name;
        }

        public override bool Equals(object obj)
        {
            if (obj is Customer customer)
            {
                return customer.CustomerId.Equals(CustomerId);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CustomerId);
        }

        public override string ToString()
        {
            return "Customer: " + CustomerId + " name: " + Name;
        }
    }
}