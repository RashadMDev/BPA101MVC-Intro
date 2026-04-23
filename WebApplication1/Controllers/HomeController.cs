using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Product product1 = new Product
            {
                Id = 1,
                Name = "Apple iPhone 14 Pro",
                Price = 999.99,
                ImageUrl = "https://picsum.photos/seed/iphone14/400/300"
            };

            Product product2 = new Product
            {
                Id = 2,
                Name = "Samsung Galaxy S23",
                Price = 899.99,
                ImageUrl = "https://picsum.photos/seed/galaxys23/400/300"
            };

            Product product3 = new Product
            {
                Id = 3,
                Name = "Sony WH-1000XM5 Headphones",
                Price = 349.99,
                ImageUrl = "https://picsum.photos/seed/sonyheadphones/400/300"
            };

            Product product4 = new Product
            {
                Id = 4,
                Name = "Dell XPS 13 Laptop",
                Price = 1199.99,
                ImageUrl = "https://picsum.photos/seed/dellxps/400/300"
            };

            Product product5 = new Product
            {
                Id = 5,
                Name = "Apple Watch Series 9",
                Price = 429.99,
                ImageUrl = "https://picsum.photos/seed/applewatch/400/300"
            };
            List<Product> products = new List<Product> { product1, product2, product3, product4, product5 };
            return View(products);
        }
    }
}
