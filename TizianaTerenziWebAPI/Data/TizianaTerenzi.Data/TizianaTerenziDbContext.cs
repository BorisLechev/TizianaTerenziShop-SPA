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

        public DbSet<FragranceGroup> FragranceGroups { get; set; }

        public DbSet<Note> Notes { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderStatus> OrderStatuses { get; set; }

        public DbSet<DiscountCode> DiscountCodes { get; set; }

        public DbSet<Subscriber> Subscribers { get; set; }

        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DiscountCode>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Subscriber>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Product>()
                .HasOne(p => p.ProductType)
                .WithMany(pt => pt.Products)
                .HasForeignKey(p => p.ProductTypeId);

            //modelBuilder.Entity<Product>()
            //    .HasMany(p => p.TopNotes)
            //    .WithMany(p => p.)
            //    .HasForeignKey(p => p.NoteId);
            //modelBuilder.Entity<ProductsNotes>()
            //     .HasOne(p => p.Product)
            //     .WithMany(p => p.MiddleNotes)
            //     .HasForeignKey(p => p.ProductId);
            //modelBuilder.Entity<ProductsNotes>()
            //     .HasOne(p => p.Product)
            //     .WithMany(p => p.BaseNotes)
            //     .HasForeignKey(p => p.ProductId);

            //modelBuilder.Entity<Product>()
            //    .HasOne(p => p.ProductGroup)
            //    .WithMany(pt => pt.Products)
            //    .HasForeignKey(p => p.ProductGroupId);

            modelBuilder.Entity<Review>()
               .Property(p => p.Id)
               .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<OrderProduct>()
                .Property(p => p.Id)
                .ValueGeneratedOnAdd();

            //modelBuilder.Entity<Order>()
            //    .HasOne(p => p.Status)
            //    .WithOne(pt => pt.Id)
            //    .HasForeignKey(p => p.ProductTypeId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
