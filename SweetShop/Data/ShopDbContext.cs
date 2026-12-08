using Microsoft.EntityFrameworkCore;
using MVC_Intro.Models;

namespace MVC_Intro.Data
{
    public class ShopDbContext : DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
