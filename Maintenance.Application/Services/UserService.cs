
using Maintenance.Application.Interfaces.Identity;
using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Models.DTOs.User;


namespace Maintenance.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserIdentityManager _identityManager;

    public UserService(
        IUserRepository userRepository,
        IUserIdentityManager identityManager)
    {
        _userRepository = userRepository;
        _identityManager = identityManager;
    }

    public async Task<CreateUserResultDto> CreateUserAsync(
        CreateUserDto dto)
    {
        return await _identityManager.CreateUserAsync(dto);
    }


    public async Task<List<UserListItemDto>> GetAllUsersAsync(
        int pageNumber,
        int pageSize)
    {
        return await _userRepository.GetAllUsersAsync(
            pageNumber,
            pageSize);
    }

}
