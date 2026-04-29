using LiquorShop.Models;

namespace LiquorShop.Models.ViewModels
{
    public class HomeVM
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<RecentBlog> RecentBlogs { get; set; } = new List<RecentBlog>();
    }
}