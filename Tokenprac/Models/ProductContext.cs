using Microsoft.EntityFrameworkCore;
using Tokenprac.Models;

namespace Tokenprac.Models
{
    public class ProductContext : DbContext
    {
        public ProductContext() { }

        public ProductContext(DbContextOptions<ProductContext> options) : base(options) { }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasData(new Product() { ProductId = 1, ProductName = "Jean", IsAvailable = true, ProductPrice = 800 },
                new Product() { ProductId = 2, ProductName = "Kurti", IsAvailable = false, ProductPrice = 350 });

        }
        public DbSet<Tokenprac.Models.User> User { get; set; } = default!;




    }
}
