using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Models;
using System;
using System.Threading.Tasks;

namespace SecondHandTrade.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Veritabanını oluştur
            context.Database.Migrate();

            // Migration sonrası basit doğrulama (işlevsel etkisi yoktur, sadece okuma)
            _ = context.Database;

            // Rolleri oluştur
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                // isimlendirme iyileştirmesi: roleExist -> roleExists
                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Admin kullanıcısı oluştur
            var adminUser = new ApplicationUser
            {
                UserName = "admin@secondhand.com",
                Email = "admin@secondhand.com",
                FirstName = "Admin",
                LastName = "User",
                Address = "Admin Adresi",
                EmailConfirmed = true
            };

            string adminPassword = "Admin123!";
            var user = await userManager.FindByEmailAsync(adminUser.Email);

            if (user == null)
            {
                var createPowerUser = await userManager.CreateAsync(adminUser, adminPassword);
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
