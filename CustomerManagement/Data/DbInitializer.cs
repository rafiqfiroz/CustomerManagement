using CustomerManagement.Models;
using EcommercePlatform.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CustomerManagement.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if we already have data
            if (await context.Users.AnyAsync())
            {
                return; // Database has been seeded
            }

            // Seed admin user (password: Admin@123)
            var adminPasswordHash = HashPassword("Admin@123");

            var adminUser = new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@example.com",
                FullName = "System Administrator",
                PasswordHash = adminPasswordHash,
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await context.Users.AddAsync(adminUser);

            // Seed sample customers if none exist
            if (!await context.Customers.AnyAsync())
            {
                var customers = new List<Customer>
                {
                    new Customer
                    {
                        Name = "John Doe",
                        Email = "john@example.com",
                        Phone = "1234567890",
                        Address = "123 Main St",
                        CreatedAt = DateTime.Now.AddDays(-5)
                    },
                    new Customer
                    {
                        Name = "Jane Smith",
                        Email = "jane@example.com",
                        Phone = "0987654321",
                        Address = "456 Oak Ave",
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Customer
                    {
                        Name = "Bob Johnson",
                        Email = "bob@example.com",
                        Phone = "5555555555",
                        Address = "789 Pine Rd",
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new Customer
                    {
                        Name = "Alice Williams",
                        Email = "alice@example.com",
                        Phone = "1112223333",
                        Address = "321 Elm St",
                        CreatedAt = DateTime.Now.AddDays(-2)
                    },
                    new Customer
                    {
                        Name = "Charlie Brown",
                        Email = "charlie@example.com",
                        Phone = "4445556666",
                        Address = "654 Maple Dr",
                        CreatedAt = DateTime.Now.AddDays(-4)
                    }
                };

                await context.Customers.AddRangeAsync(customers);
            }

            // Seed categories for e-commerce (if you have them)
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Electronics", Description = "Electronic devices and gadgets", IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Clothing", Description = "Fashion and apparel", IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Books", Description = "Books and magazines", IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Home & Garden", Description = "Home decor and garden supplies", IsActive = true, CreatedAt = DateTime.Now },
                    new Category { Name = "Sports", Description = "Sports equipment and accessories", IsActive = true, CreatedAt = DateTime.Now }
                };

                await context.Categories.AddRangeAsync(categories);
            }

            // Seed sample products (if you have them and no products exist)
            if (!await context.Products.AnyAsync())
            {
                var categories = await context.Categories.ToListAsync();
                if (categories.Any())
                {
                    var products = new List<Product>
                    {
                        new Product { Name = "Smartphone X", Description = "Latest smartphone with amazing features", Price = 599.99m, StockQuantity = 50, CategoryId = categories.First(c => c.Name == "Electronics").Id, IsActive = true, IsFeatured = true, CreatedAt = DateTime.Now.AddDays(-10) },
                        new Product { Name = "Laptop Pro", Description = "High-performance laptop for professionals", Price = 1299.99m, StockQuantity = 30, CategoryId = categories.First(c => c.Name == "Electronics").Id, IsActive = true, IsFeatured = true, CreatedAt = DateTime.Now.AddDays(-8) },
                        new Product { Name = "Cotton T-Shirt", Description = "Comfortable cotton t-shirt", Price = 19.99m, StockQuantity = 100, CategoryId = categories.First(c => c.Name == "Clothing").Id, IsActive = true, IsFeatured = false, CreatedAt = DateTime.Now.AddDays(-5) },
                        new Product { Name = "Programming Guide", Description = "Complete guide to programming", Price = 49.99m, StockQuantity = 75, CategoryId = categories.First(c => c.Name == "Books").Id, IsActive = true, IsFeatured = true, CreatedAt = DateTime.Now.AddDays(-3) }
                    };

                    await context.Products.AddRangeAsync(products);
                }
            }

            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}