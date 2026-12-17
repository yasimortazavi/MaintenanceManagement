using Maintenance.Application.Models.DTOs.User;

namespace Maintenance.Application.Interfaces.Servicses;

public interface IUserService
{
    Task<CreateUserResultDto> CreateUserAsync(CreateUserDto dto);

    Task<List<UserListItemDto>> GetAllUsersAsync();
}
