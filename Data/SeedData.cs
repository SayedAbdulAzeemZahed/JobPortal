using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

public class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roleNames = { "Admin", "User" };
        IdentityResult roleResult;

        foreach (var roleName in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var poweruser = new IdentityUser
        {
            UserName = "King",
            Email = "King@King.com"
        };

        string userPassword = "<SEED_USER_PASSWORD>"; // placeholder: replace with a value that satisfies Identity's password policy before seeding
        var user = await userManager.FindByEmailAsync("King@King.com");

        if (user == null)
        {
            var createPowerUser = await userManager.CreateAsync(poweruser, userPassword);
            if (createPowerUser.Succeeded)
            {
                await userManager.AddToRoleAsync(poweruser, "Admin");
            }
        }
    }
}
