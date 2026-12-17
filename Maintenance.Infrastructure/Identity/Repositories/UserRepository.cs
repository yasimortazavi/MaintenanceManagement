
using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Application.Models.DTOs.User;
using Maintenance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maintenance.Infrastructure.Identity.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MaintenanceDbContext _context;

    public UserRepository(MaintenanceDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserListItemDto>> GetAllUsersAsync()
    {
        var query = await (
            from user in _context.Users.AsNoTracking()

            join userRole in _context.UserRoles.AsNoTracking()
                on user.Id equals userRole.UserId into userRoles

            from userRole in userRoles.DefaultIfEmpty()

            join role in _context.Roles.AsNoTracking()
                on (userRole == null ? null : userRole.RoleId)
                equals role.Id into roles

            from role in roles.DefaultIfEmpty()

            select new
            {
                user.Id,
                user.UserName,
                user.Email,
                RoleName = role == null ? null : role.Name
            }
        ).ToListAsync();

        return query
            .GroupBy(x => new
            {
                x.Id,
                x.UserName,
                x.Email
            })
            .Select(group => new UserListItemDto
            {
                Id = group.Key.Id,
                UserName = group.Key.UserName ?? string.Empty,
                Email = group.Key.Email ?? string.Empty,
                Roles = group
                    .Where(x => x.RoleName != null)
                    .Select(x => x.RoleName!)
                    .Distinct()
                    .ToList()
            })
            .ToList();
    }
}
