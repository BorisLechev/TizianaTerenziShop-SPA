namespace TizianaTerenzi.Data
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using TizianaTerenzi.Data.Models;

    public class TizianaTerenziDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public TizianaTerenziDbContext(DbContextOptions options) 
            : base(options)
        {
        }

        public DbSet<Log> Logs { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductType> ProductTypes { get; set; }

        public DbSet<ProductGroup> ProductGroups { get; set; }

        public DbSet<Note> Notes { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderStatus> OrderStatuses { get; set; }

        public DbSet<Review> Reviews { get; set; }
    }
}
