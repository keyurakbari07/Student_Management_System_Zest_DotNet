using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAdminAsync(ApplicationDbContext context, IPasswordHasher passwordHasher, IConfiguration configuration)
        {
            var adminUsername = configuration["Admin:Username"] ?? "admin";
            var adminEmail = configuration["Admin:Email"] ?? "admin@zest.com";
            
            // Check if a user with this username or email already exists in the database
            var exists = await context.Users.AnyAsync(u => u.Username == adminUsername || u.Email == adminEmail);
            if (!exists)
            {
                var adminPassword = configuration["Admin:Password"];
                if (string.IsNullOrWhiteSpace(adminPassword))
                {
                    throw new InvalidOperationException("Default Admin password is not configured. Please define 'Admin:Password' or the 'Admin__Password' environment variable in your .env file.");
                }
                var adminUser = new User
                {
                    Username = adminUsername,
                    Email = adminEmail,
                    PasswordHash = passwordHasher.HashPassword(adminPassword),
                    Role = "Admin",
                    CreatedDate = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
                Console.WriteLine($"[DbInitializer] Seeded default Admin user '{adminUsername}' with password: {adminPassword}");
            }

            // Seed sample students if database is empty
            if (!await context.Students.AnyAsync())
            {
                context.Students.AddRange(
                    new Student { Name = "John Doe", Email = "john.doe@example.com", Age = 20, Course = "Computer Science", CreatedDate = DateTime.UtcNow },
                    new Student { Name = "Jane Smith", Email = "jane.smith@example.com", Age = 22, Course = "Information Technology", CreatedDate = DateTime.UtcNow },
                    new Student { Name = "Bob Johnson", Email = "bob.johnson@example.com", Age = 21, Course = "Data Science", CreatedDate = DateTime.UtcNow }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("[DbInitializer] Seeded sample student records.");
            }
        }
    }
}
