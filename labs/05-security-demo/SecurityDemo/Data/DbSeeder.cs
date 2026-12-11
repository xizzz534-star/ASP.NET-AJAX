using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecurityDemo.Models;

namespace SecurityDemo.Data;

public static class DbSeeder
{
    public static readonly string[] Roles = { "Admin", "Author", "User" };

    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var admin = await EnsureUserAsync(userManager, "admin@demo.com", "Администратор", "Admin123", "Admin", 30);
        var author = await EnsureUserAsync(userManager, "author@demo.com", "Автор Анна", "Author123", "Author", 25);
        await EnsureUserAsync(userManager, "user@demo.com", "Обычный Пользователь", "User1234", "User", 16);

        if (!await db.Tasks.AnyAsync())
        {
            db.Tasks.AddRange(
                new TaskItem { Title = "Задача админа", Description = "Её видят все, редактирует только админ", UserId = admin.Id },
                new TaskItem { Title = "Задача Анны", Description = "Редактирует Анна или админ", UserId = author.Id });
            await db.SaveChangesAsync();
        }
    }

    private static async Task<AppUser> EnsureUserAsync(
        UserManager<AppUser> um, string email, string fullName, string password, string role, int age)
    {
        var user = await um.FindByEmailAsync(email);
        if (user != null) return user;

        user = new AppUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
        var result = await um.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await um.AddToRoleAsync(user, role);
        await um.AddClaimAsync(user, new Claim("Age", age.ToString()));
        return user;
    }
}
