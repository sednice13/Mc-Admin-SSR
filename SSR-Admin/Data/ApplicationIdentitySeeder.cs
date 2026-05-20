using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SSR_Admin.Configuration;

namespace SSR_Admin.Data;

public static class ApplicationIdentitySeeder
{
    private const string AdminRoleName = "Admin";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        using var scope = services.CreateScope();

        var options = scope.ServiceProvider.GetRequiredService<IOptions<AdminBootstrapOptions>>().Value;
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync(AdminRoleName))
        {
            var createRoleResult = await roleManager.CreateAsync(new IdentityRole(AdminRoleName));
            if (!createRoleResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create '{AdminRoleName}' role: {string.Join(", ", createRoleResult.Errors.Select(error => error.Description))}");
            }
        }

        var adminUser = await userManager.FindByNameAsync(options.Username) ??
                        await userManager.FindByEmailAsync(options.Email);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = options.Username,
                Email = options.Email,
                EmailConfirmed = true
            };

            var createUserResult = await userManager.CreateAsync(adminUser, options.Password);
            if (!createUserResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create bootstrap admin user: {string.Join(", ", createUserResult.Errors.Select(error => error.Description))}");
            }
        }
        else
        {
            adminUser.UserName = options.Username;
            adminUser.Email = options.Email;
            adminUser.EmailConfirmed = true;

            var updateUserResult = await userManager.UpdateAsync(adminUser);
            if (!updateUserResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update bootstrap admin user: {string.Join(", ", updateUserResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.CheckPasswordAsync(adminUser, options.Password))
        {
            var hasPassword = await userManager.HasPasswordAsync(adminUser);
            IdentityResult passwordResult;

            if (hasPassword)
            {
                var resetToken = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                passwordResult = await userManager.ResetPasswordAsync(adminUser, resetToken, options.Password);
            }
            else
            {
                passwordResult = await userManager.AddPasswordAsync(adminUser, options.Password);
            }

            if (!passwordResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to set bootstrap admin password: {string.Join(", ", passwordResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, AdminRoleName))
        {
            var addToRoleResult = await userManager.AddToRoleAsync(adminUser, AdminRoleName);
            if (!addToRoleResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to add bootstrap admin user to '{AdminRoleName}' role: {string.Join(", ", addToRoleResult.Errors.Select(error => error.Description))}");
            }
        }

        logger.LogInformation("Bootstrap admin ready. Username: {Username}, email: {Email}", options.Username, options.Email);
    }
}
