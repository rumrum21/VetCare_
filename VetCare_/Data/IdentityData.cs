
using Microsoft.AspNetCore.Identity;

namespace VetCare_.Data
{
    public static class IdentityDataInitializer
    {
        public static async Task SeedRolesAndAdmin(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Veteriner", "HayvanSahibi" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminUserName = "admin";
            string adminEmail = "admin@vetcare.com";
            string adminPassword = "VetCare123";

            var admin = await userManager.FindByNameAsync(adminUserName);

            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
                else
                {
                    throw new Exception(
                        string.Join(", ", result.Errors.Select(x => x.Description)));
                }
            }
            else if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
