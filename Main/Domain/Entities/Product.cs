using System;

namespace Solution2.Domain.Entities
{
    public class Product
    {
        public  string ProductId { get; private set; }
        
        public decimal Price { get; }

        public Product(string id, decimal price)
        {
            ProductId = id;
            Price = price;
        }

        public override bool Equals(object obj)
        {
            if (obj is Product product)
            {
                return product.ProductId.Equals(ProductId);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductId);
        }

        public override string ToString()
        {
            return "Product: " + ProductId;
        }
    }
}
