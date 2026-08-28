using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Turochkin50321.UI.Data;

public class DbInitializer
{
    public static async Task SetupIdentityAdmin(
        WebApplication application)
    {
        using var scope =
            application.Services.CreateScope();

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

        var user =
            await userManager.FindByEmailAsync(
                "admin@gmail.com");

        if (user == null)
        {
            user = new ApplicationUser();

            await userManager.SetEmailAsync(
                user,
                "admin@gmail.com");

            await userManager.SetUserNameAsync(
                user,
                "admin@gmail.com");

            user.EmailConfirmed = true;

            var result =
                await userManager.CreateAsync(
                    user,
                    "123456");

            if (!result.Succeeded)
            {
                return;
            }
        }

        var claims =
            await userManager.GetClaimsAsync(user);

        var hasAdminClaim =
            claims.Any(c =>
                c.Type == ClaimTypes.Role &&
                c.Value == "admin");

        if (!hasAdminClaim)
        {
            await userManager.AddClaimAsync(
                user,
                new Claim(
                    ClaimTypes.Role,
                    "admin"));
        }
    }
}