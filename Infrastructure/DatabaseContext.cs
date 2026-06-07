using Microsoft.EntityFrameworkCore;
using mock_test2.Models;
using System.ComponentModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace mock_test2.Infrastructure
{
    public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
    {
        //dotnet ef migrations add InitialCreate

        //dotnet ef database update

        //Only configure relations

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Status> Statuses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //ProductOrders
            // Product ---<= ProductOrder =>--- Order
            modelBuilder.Entity<ProductOrder>()
                .HasKey(p => new { p.OrderId, p.ProductId});

            modelBuilder.Entity<ProductOrder>()
                .HasOne(p => p.Product)
                .WithMany(p => p.ProductOrders)
                .HasForeignKey(p => p.ProductId);

            modelBuilder.Entity<ProductOrder>()
                .HasOne(p => p.Order)
                .WithMany(o => o.ProductOrders)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order
            // Client ---<= Order =>--- Status
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Status)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            //Seeding
            modelBuilder.Entity<Product>().HasData(
                    new Product { Id = 1, Name = "CocaCola", Price = 7.50M},
                    new Product { Id = 2, Name = "Mars Bar", Price = 3.50M}
                );

            modelBuilder.Entity<Client>().HasData(
                    new Client { Id = 1, FirstName = "Jerry", LastName = "Smith"},
                    new Client { Id = 2, FirstName = "Jack", LastName = "Black"}
                );

            modelBuilder.Entity<Status>().HasData(
                    new Status { Id = 1, Name = "In Progress"},
                    new Status { Id = 2, Name = "Completed"}
                );

            modelBuilder.Entity<Order>().HasData(
                    new Order { Id = 1, CreatedAt = new DateTime(2026, 06, 01), ClientId = 1, StatusId = 1},
                    new Order { Id = 2, CreatedAt = new DateTime(2026, 06, 01), FulfilledAt = new DateTime(2026, 06, 03), ClientId = 2, StatusId = 2}
                );

            modelBuilder.Entity<ProductOrder>().HasData(
                    new ProductOrder { ProductId = 1, OrderId = 1, Amount = 3},
                    new ProductOrder { ProductId = 2, OrderId = 1, Amount = 4},
                    new ProductOrder { ProductId = 1, OrderId = 2, Amount = 5},
                    new ProductOrder { ProductId = 2, OrderId = 2, Amount = 2}
                );

        }

    }
}
