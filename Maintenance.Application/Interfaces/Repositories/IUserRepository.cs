
using Maintenance.Application.Models.DTOs.User;


namespace Maintenance.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<List<UserListItemDto>> GetAllUsersAsync(
        int pageNumber,
        int pageSize);
}

