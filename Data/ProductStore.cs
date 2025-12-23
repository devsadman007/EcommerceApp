using EcommerceApp.Models;

namespace EcommerceApp.Data
{
    public static class ProductStore
    {
        public static List<Product> Products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Description = "Gaming Laptop",
                Price = 85000,
                StockQuantity = 10
            },
            new Product
            {
                Id = 2,
                Name = "Smartphone",
                Description = "Android Phone",
                Price = 35000,
                StockQuantity = 20
            }
        };
    }
}
