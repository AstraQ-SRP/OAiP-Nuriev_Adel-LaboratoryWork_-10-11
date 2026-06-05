using Microsoft.EntityFrameworkCore;
using VoidAurora.Data;
using VoidAurora.Helpers;
using VoidAurora.Models;

namespace VoidAurora.Services;

public static class AuthService
{
    public static User Register(string fullName, string email, string phone, string address, string password, string confirmPassword, bool isAdmin)
    {
        ValidationHelper.EnsureRegistrationData(fullName, email, phone, address, password, confirmPassword);

        using var context = new ApplicationDbContext();
        var normalizedEmail = email.Trim().ToLower();
        if (context.Users.Any(u => u.Email.ToLower() == normalizedEmail))
        {
            throw new InvalidOperationException("Пользователь с таким email уже существует.");
        }

        var roleName = isAdmin ? "Admin" : "User";
        var role = context.Roles.FirstOrDefault(r => r.Name == roleName)
                   ?? throw new InvalidOperationException("Не найдена роль пользователя.");

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            Phone = phone.Trim(),
            Address = address.Trim(),
            PasswordHash = PasswordHelper.HashPassword(password),
            CreatedAt = DateTime.Now,
            RoleId = role.Id
        };

        context.Users.Add(user);
        context.SaveChanges();

        return context.Users.Include(u => u.Role).First(u => u.Id == user.Id);
    }

    public static User Login(string email, string password)
    {
        ValidationHelper.EnsureLoginData(email, password);

        using var context = new ApplicationDbContext();
        var normalizedEmail = email.Trim().ToLower();
        var user = context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Email.ToLower() == normalizedEmail);

        if (user is null || !PasswordHelper.VerifyPassword(password, user.PasswordHash))
        {
            throw new InvalidOperationException("Неверный email или пароль.");
        }

        return user;
    }

    public static void UpdatePasswordByEmail(string email, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            throw new InvalidOperationException("Новый пароль должен содержать минимум 6 символов.");
        }

        using var context = new ApplicationDbContext();
        var normalizedEmail = email.Trim().ToLower();
        var user = context.Users.FirstOrDefault(u => u.Email.ToLower() == normalizedEmail)
                   ?? throw new InvalidOperationException("Пользователь не найден.");

        user.PasswordHash = PasswordHelper.HashPassword(newPassword);
        context.SaveChanges();
    }

    public static User GetUserByEmail(string email)
    {
        using var context = new ApplicationDbContext();
        var normalizedEmail = email.Trim().ToLower();
        return context.Users.Include(u => u.Role).FirstOrDefault(u => u.Email.ToLower() == normalizedEmail)
               ?? throw new InvalidOperationException("Пользователь не найден.");
    }

    public static User GetUserById(int userId)
    {
        using var context = new ApplicationDbContext();
        return context.Users.Include(u => u.Role).First(u => u.Id == userId);
    }
}
