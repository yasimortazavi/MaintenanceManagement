
using Maintenance.Application.Users;
using Maintenance.Application.Users.DTOs;
using Maintenance.Application.Users.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Maintenance.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(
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

        // Check whether the selected role exists
        if (!await _roleManager.RoleExistsAsync(dto.Role))
        {
            result.Errors.Add("نقش انتخاب‌شده معتبر نیست.");
            return result;
        }

        // Check duplicate username
        var existingUser = await _userManager.FindByNameAsync(dto.UserName);

        if (existingUser != null)
        {
            result.Errors.Add("این نام کاربری قبلاً ثبت شده است.");
            return result;
        }

        // Create user
        var user = new IdentityUser
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var createResult = await _userManager.CreateAsync(
            user,
            dto.Password);

        if (!createResult.Succeeded)
        {
            result.Errors.AddRange(
                createResult.Errors.Select(e => e.Description));

            return result;
        }

        // Assign role
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            dto.Role);

        if (!roleResult.Succeeded)
        {
            // Roll back user creation if role assignment fails
            await _userManager.DeleteAsync(user);

            result.Errors.AddRange(
                roleResult.Errors.Select(e => e.Description));

            return result;
        }

        result.Succeeded = true;

        return result;
    }

    public async Task<List<UserListItemDto>> GetAllUsersAsync()
    {
        var users = _userManager.Users.ToList();

        var result = new List<UserListItemDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            result.Add(new UserListItemDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            });
        }

        return result;
    }

}
