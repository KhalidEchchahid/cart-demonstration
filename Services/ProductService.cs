using EcommerceCart.Models;

namespace EcommerceCart.Services
{
    public class ProductService
    {
        private static readonly List<Product> _products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop Pro 15\"",
                Description = "High-performance laptop with 16GB RAM",
                Price = 1299.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=Laptop"
            },
            new Product
            {
                Id = 2,
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with 6 buttons",
                Price = 29.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=Mouse"
            },
            new Product
            {
                Id = 3,
                Name = "Mechanical Keyboard",
                Description = "RGB mechanical keyboard with blue switches",
                Price = 89.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=Keyboard"
            },
            new Product
            {
                Id = 4,
                Name = "USB-C Hub",
                Description = "7-in-1 USB-C hub with HDMI and SD card reader",
                Price = 45.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=USB+Hub"
            },
            new Product
            {
                Id = 5,
                Name = "Webcam HD",
                Description = "1080p HD webcam with built-in microphone",
                Price = 79.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=Webcam"
            },
            new Product
            {
                Id = 6,
                Name = "Monitor 27\"",
                Description = "4K IPS monitor with HDR support",
                Price = 399.99m,
                ImageUrl = "https://via.placeholder.com/200x200?text=Monitor"
            }
        };

        public List<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}
