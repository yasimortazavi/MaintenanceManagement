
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

    public async Task<List<UserListItemDto>> GetAllUsersAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 2;

        pageSize = Math.Min(pageSize, 100);

        return await _context.Users
            .OrderBy(user => user.UserName)
            .ThenBy(user => user.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserListItemDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,

                Roles = (
                    from userRole in _context.UserRoles
                    join role in _context.Roles
                        on userRole.RoleId equals role.Id
                    where userRole.UserId == user.Id
                    select role.Name!
                ).ToList()
            })
            .ToListAsync();
    }


}
