using BlogPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            await CreateRoleIfNotExists(roleManager, "Admin");
            await CreateRoleIfNotExists(roleManager, "User");

            // Create admin user
            await CreateAdminUser(userManager);

            // Create sample categories and posts
            await CreateSampleData(context);
        }

        private static async Task CreateRoleIfNotExists(RoleManager<IdentityRole<Guid>> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }
        }

        private static async Task CreateAdminUser(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@blogplatform.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        private static async Task CreateSampleData(ApplicationDbContext context)
        {
            // Create sample categories if none exist
            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Name = "Technology", Description = "Posts about technology and programming" },
                    new Category { Name = "Lifestyle", Description = "Posts about lifestyle and personal development" },
                    new Category { Name = "Travel", Description = "Posts about travel experiences and tips" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();

                // Get admin user for sample posts
                var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@blogplatform.com");

                if (adminUser != null)
                {
                    var posts = new[]
                    {
                        new Post
                        {
                            Title = "Welcome to Blog Platform",
                            Content = "This is the first post on our blog platform. Welcome to our community of writers and readers!",
                            Excerpt = "Welcome to our blog platform",
                            IsPublished = true,
                            PublishedAt = DateTime.UtcNow,
                            AuthorId = adminUser.Id,
                            CategoryId = categories[0].Id
                        },
                        new Post
                        {
                            Title = "Getting Started with ASP.NET MVC",
                            Content = "ASP.NET MVC is a powerful framework for building web applications. In this post, we'll explore the basics...",
                            Excerpt = "Learn the basics of ASP.NET MVC",
                            IsPublished = true,
                            PublishedAt = DateTime.UtcNow.AddDays(-1),
                            AuthorId = adminUser.Id,
                            CategoryId = categories[0].Id
                        },
                        new Post
                        {
                            Title = "Healthy Living Tips",
                            Content = "Maintaining a healthy lifestyle is important for everyone. Here are some tips to get you started...",
                            Excerpt = "Tips for a healthy lifestyle",
                            IsPublished = true,
                            PublishedAt = DateTime.UtcNow.AddDays(-2),
                            AuthorId = adminUser.Id,
                            CategoryId = categories[1].Id
                        }
                    };

                    await context.Posts.AddRangeAsync(posts);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
