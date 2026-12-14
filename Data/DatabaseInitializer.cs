using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NoteManager.Models;

namespace NoteManager.Data
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!await context.Users.AnyAsync(
                u => u.Username == "admin"))
            {
                var admin = new User
                {
                    Username = "admin",
                    Role = "Admin"
                };

                var passwordHasher = new PasswordHasher<User>();

                admin.PasswordHash = passwordHasher.HashPassword(
                    admin, "NoteAdmin123!");

                context.Users.Add(admin);

                await context.SaveChangesAsync();
            }
        }
    }
}