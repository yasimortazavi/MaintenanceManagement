
using Maintenance.Application.Models.DTOs.User;



namespace Maintenance.Application.Interfaces.Services;

public interface IUserService
{
    Task<CreateUserResultDto> CreateUserAsync(CreateUserDto dto);

    Task<List<UserListItemDto>> GetAllUsersAsync(
        int pageNumber,
        int pageSize);
}
