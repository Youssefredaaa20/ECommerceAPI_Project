using ECommerceAPI.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceAPI.Data.Context
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // 1. Seed Roles
            var roles = new[] { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Admin User
            if (await userManager.FindByEmailAsync("admin@ecommerce.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@ecommerce.com",
                    Email = "admin@ecommerce.com",
                    FirstName = "System",
                    LastName = "Admin",
                    Address = "Admin Street"
                };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Seed Normal User
            if (await userManager.FindByEmailAsync("user@ecommerce.com") == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "user@ecommerce.com",
                    Email = "user@ecommerce.com",
                    FirstName = "Test",
                    LastName = "User",
                    Address = "User Street"
                };
                await userManager.CreateAsync(user, "User123!");
                await userManager.AddToRoleAsync(user, "User");
            }

            // 4. Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Electronics", Description = "Electronic devices and accessories" },
                    new Category { Name = "Clothing", Description = "Men and women clothing" },
                    new Category { Name = "Books", Description = "Physical and digital books" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // 5. Seed Products
            if (!await context.Products.AnyAsync())
            {
                var electronicsId = await context.Categories.Where(c => c.Name == "Electronics").Select(c => c.Id).FirstOrDefaultAsync();
                var clothingId = await context.Categories.Where(c => c.Name == "Clothing").Select(c => c.Id).FirstOrDefaultAsync();
                var booksId = await context.Categories.Where(c => c.Name == "Books").Select(c => c.Id).FirstOrDefaultAsync();

                var products = new List<Product>
                {
                    new Product { Title = "Smartphone X", Description = "Latest smartphone with great features.", Price = 999.99m, Count = 50, CategoryId = electronicsId },
                    new Product { Title = "Wireless Headphones", Description = "Noise-cancelling wireless headphones.", Price = 199.50m, Count = 100, CategoryId = electronicsId },
                    new Product { Title = "Gaming Laptop", Description = "High performance laptop for gaming.", Price = 1499.00m, Count = 20, CategoryId = electronicsId },
                    new Product { Title = "Cotton T-Shirt", Description = "100% cotton casual t-shirt.", Price = 19.99m, Count = 200, CategoryId = clothingId },
                    new Product { Title = "Jeans", Description = "Blue denim jeans.", Price = 49.99m, Count = 150, CategoryId = clothingId },
                    new Product { Title = "C# Programming Book", Description = "Learn C# and .NET step by step.", Price = 39.99m, Count = 75, CategoryId = booksId },
                    new Product { Title = "Clean Architecture", Description = "Software structure and design guide.", Price = 45.00m, Count = 60, CategoryId = booksId }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
