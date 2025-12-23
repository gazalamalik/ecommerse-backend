
using GlamoraAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GlamoraAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
       
        public DbSet<Banner> Banners { get; set; }

        public DbSet<ProductCategory> ProductCategory { get; set; }

        public DbSet<Product> Product { get; set; }

        public DbSet<ProductImages>productImages { get; set; }
        /*  public DbSet<CartItem> CartItems { get; set; }
          public DbSet<WishlistItem> WishlistItems { get; set; }
          public DbSet<Order> Orders { get; set; }*/
    }

}
