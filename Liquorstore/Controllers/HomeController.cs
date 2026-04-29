using Microsoft.AspNetCore.Mvc;
using LiquorShop.Models;
using LiquorShop.Models.ViewModels;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Coca Cola", Price = 1.50m, ImageUrl = "/images/cocacola.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
                new Product { Id = 2, Name = "Pepsi", Price = 1.40m, ImageUrl = "/images/pepsi.jpg", Category = "Soft Drink", Seller = "PepsiCo" },
                new Product { Id = 3, Name = "Fanta Orange", Price = 1.30m, ImageUrl = "/images/fanta.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
                new Product { Id = 4, Name = "Sprite", Price = 1.30m, ImageUrl = "/images/sprite.jpg", Category = "Soft Drink", Seller = "Coca-Cola Company" },
                new Product { Id = 5, Name = "Red Bull", Price = 2.80m, ImageUrl = "/images/redbull.jpg", Category = "Energy Drink", Seller = "Red Bull GmbH" },
                new Product { Id = 6, Name = "Monster Energy", Price = 3.00m, ImageUrl = "/images/monster.jpg", Category = "Energy Drink", Seller = "Monster Beverage" },
                new Product { Id = 7, Name = "Ayran", Price = 1.00m, ImageUrl = "/images/ayran.jpg", Category = "Dairy Drink", Seller = "Local Brand" },
                new Product { Id = 8, Name = "Fresh Orange Juice", Price = 2.50m, ImageUrl = "/images/orangejuice.jpg", Category = "Juice", Seller = "Fresh Market" }
            };

            var blogs = new List<RecentBlog>
            {
                new RecentBlog
                {
                    Id = 1,
                    Title = "Our Signature Drinks Are Now Available",
                    Description = "Discover our newly crafted signature drinks...",
                    ImageUrl = "/images/blog1.jpg"
                },
                new RecentBlog
                {
                    Id = 2,
                    Title = "Live Music Nights Every Friday",
                    Description = "Join us every Friday for live music...",
                    ImageUrl = "/images/blog2.jpg"
                },
                new RecentBlog
                {
                    Id = 3,
                    Title = "Fresh & Organic Ingredients",
                    Description = "We use only fresh and organic ingredients...",
                    ImageUrl = "/images/blog3.jpg"
                },
                new RecentBlog
                {
                    Id = 4,
                    Title = "New Summer Menu Launched",
                    Description = "Our summer menu is finally here!",
                    ImageUrl = "/images/blog4.jpg"
                },
                new RecentBlog
                {
                    Id = 5,
                    Title = "Private Events & Reservations",
                    Description = "Planning a special event?",
                    ImageUrl = "/images/blog5.jpg"
                },
                new RecentBlog
                {
                    Id = 6,
                    Title = "Top Rated Customer Experience",
                    Description = "Thanks to our amazing guests...",
                    ImageUrl = "/images/blog6.jpg"
                }
            };

            HomeVM viewModel = new HomeVM
            {
                Products = products,
                RecentBlogs = blogs
            };

            return View(viewModel);
        }
    }
}