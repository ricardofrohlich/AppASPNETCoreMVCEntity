using Microsoft.AspNetCore.Identity;

namespace AppASPNETCoreMVCEntity.Data
{
    public static class SeedIdentity
    {
        public static async Task CriarAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();      // UserManager e RoleManager são Scoped
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            var admin = await userManager.FindByEmailAsync("admin@email.com");
            if (admin == null)
            {
                admin = new IdentityUser { UserName = "admin@email.com", Email = "admin@email.com" };
                await userManager.CreateAsync(admin, "Admin123");   // senha fixa só em aula!
            }
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
