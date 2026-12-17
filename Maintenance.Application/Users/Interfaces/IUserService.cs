
using Maintenance.Application.Users.DTOs;

namespace Maintenance.Application.Users.Interfaces;

public interface IUserService
{
    Task<CreateUserResultDto> CreateUserAsync(CreateUserDto dto);

    Task<List<UserListItemDto>> GetAllUsersAsync();
}
