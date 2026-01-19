using CosmeticWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CosmeticWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Blog>? Blogs { get; set; }
        public DbSet<Order>? Orders { get; set; }
        public DbSet<Product>? Products { get; set; }
        public DbSet<Gallery>? Galleries { get; set; }
        public DbSet<Wishlist>? Wishlists { get; set; }
        public DbSet<Category>? Categories { get; set; }
        public DbSet<ContactUs>? ContactUs { get; set; }
        public DbSet<OrderItem>? OrderItems { get; set; }
        public DbSet<HomeSlider>? homeSliders { get; set; }
        public DbSet<Subscribe>? Subscribtions { get; set; }
        public DbSet<Testimonial>? Testimonials { get; set; }
        public DbSet<CosmeticTeamMember>? CosmeticTeamMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var property in modelBuilder.Model.GetEntityTypes()
               .SelectMany(t => t.GetProperties())
               .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }


            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name)
                .HasDatabaseName("Index_ProductName");


            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUser>()
               .HasIndex(u => u.Email)
               .IsUnique()
               .HasDatabaseName("Index_UserEmail");

            modelBuilder.Entity<Order>()
               .HasIndex(o => o.CustomerEmail)
               .HasDatabaseName("Index_OrderEmail");

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Status)
                .HasDatabaseName("Index_OrderStatus");
        }
    }
}