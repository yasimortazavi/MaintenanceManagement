
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Maintenance.Infrastructure.Identity;

public class IdentitySeeder
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public IdentitySeeder(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        // Create Admin role
        const string adminRole = "Admin";

        if (!await _roleManager.RoleExistsAsync(adminRole))
        {
            var result = await _roleManager.CreateAsync(
                new IdentityRole(adminRole));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        // Create User role
        const string userRole = "User";

        if (!await _roleManager.RoleExistsAsync(userRole))
        {
            var result = await _roleManager.CreateAsync(
                new IdentityRole(userRole));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        // Read initial Admin credentials
        var userName = _configuration["InitialAdmin:UserName"];
        var password = _configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "اطلاعات کاربر اولیه در تنظیمات تعریف نشده است.");
        }

        // Find or create Admin user
        var user = await _userManager.FindByNameAsync(userName);

        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = userName
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        // Assign Admin role
        if (!await _userManager.IsInRoleAsync(user, adminRole))
        {
            var result = await _userManager.AddToRoleAsync(user, adminRole);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
