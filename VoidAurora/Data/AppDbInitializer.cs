using Microsoft.EntityFrameworkCore;
using VoidAurora.Helpers;
using VoidAurora.Models;

namespace VoidAurora.Data;

public static class AppDbInitializer
{
    public static void Initialize()
    {
        using var context = new ApplicationDbContext();
        context.Database.Migrate();
        EnsureAdmin(context);
    }

    private static void EnsureAdmin(ApplicationDbContext context)
    {
        var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");
        if (adminRole is null)
        {
            adminRole = new Role { Name = "Admin" };
            context.Roles.Add(adminRole);
            context.SaveChanges();
        }

        var adminExists = context.Users.Any(u => u.Email == "admin@voidaurora.local");
        if (adminExists)
        {
            return;
        }

        context.Users.Add(new User
        {
            FullName = "Главный администратор",
            Email = "admin@voidaurora.local",
            PasswordHash = PasswordHelper.HashPassword("Admin123!"),
            Phone = "+7 (900) 000-00-00",
            Address = "Панель управления VoidAurora",
            CreatedAt = DateTime.Now,
            RoleId = adminRole.Id
        });

        context.SaveChanges();
    }
}
