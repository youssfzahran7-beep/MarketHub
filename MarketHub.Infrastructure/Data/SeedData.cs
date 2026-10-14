using MarketHub.Domain.Entityes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MarketHub.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration config)
        {
            // ═══ 1- أنشئ الـ Roles ═══
            string[] roles = { "Admin", "Vendor", "User" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole(roleName));
                }
            }

            // ═══ 2- أنشئ الـ Admin ═══
            var adminEmail = config["AdminSettings:Email"] ?? "admin@markethub.com";
            var adminPassword = config["AdminSettings:Password"] ?? "Admin@12345";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser is null)
            {
                var admin = new ApplicationUser
                {
                    FristName = "System", // تعديل ليتناسب مع الكيان الخاص بنا
                    LastName = "Admin",
                    Email = adminEmail,
                    UserName = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
                else
                {
                    // Log errors
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Admin creation failed: {errors}");
                }
            }
        }
    }
}
