using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiVendorShop.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public Guid VendorId { get; private set; }
        public int StockQuantity { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Product(string name, string description, decimal price, Guid vendorId, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Product name cannot be empty.");
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");
            if (stockQuantity < 0)
                throw new ArgumentException("Stock cannot be negative.");

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            VendorId = vendorId;
            StockQuantity = stockQuantity;
            CreatedAt = DateTime.UtcNow;
            
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentException("Price must be greater than zero.");
            Price = newPrice;
        }

        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");
            if (quantity > StockQuantity)
                throw new InvalidOperationException("Not enough stock.");
            StockQuantity -= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");
            StockQuantity += quantity;
        }
    }
}
