
using Maintenance.Application.Interfaces.Identity;
using Maintenance.Application.Models.DTOs.User;
using Microsoft.AspNetCore.Identity;

namespace Maintenance.Infrastructure.Identity;

public class IdentityUserManager : IUserIdentityManager
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityUserManager(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<CreateUserResultDto> CreateUserAsync(
        CreateUserDto dto)
    {
        var result = new CreateUserResultDto();

        if (!await _roleManager.RoleExistsAsync(dto.Role))
        {
            result.Errors.Add("نقش انتخاب‌شده معتبر نیست.");
            return result;
        }

        var existingUser = await _userManager.FindByNameAsync(dto.UserName);

        if (existingUser != null)
        {
            result.Errors.Add("این نام کاربری قبلاً ثبت شده است.");
            return result;
        }

        var user = new IdentityUser
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var createResult = await _userManager.CreateAsync(
            user, dto.Password);

        if (!createResult.Succeeded)
        {
            result.Errors.AddRange(
                createResult.Errors.Select(e => e.Description));

            return result;
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user, dto.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            result.Errors.AddRange(
                roleResult.Errors.Select(e => e.Description));

            return result;
        }

        result.Succeeded = true;
        return result;
    }
}
