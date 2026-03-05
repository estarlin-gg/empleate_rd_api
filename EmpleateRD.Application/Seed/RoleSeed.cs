using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EmpleateRD.Application.Seed
{
    public static class RoleSeed
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();


            if (roleManager.Roles.Any())
                return;

            var roles = new[]
            {
            "Company",
            "Candidate"
        };

            foreach (var role in roles)
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
