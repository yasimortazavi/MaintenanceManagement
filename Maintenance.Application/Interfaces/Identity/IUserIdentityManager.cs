using Maintenance.Application.Models.DTOs.User;

namespace Maintenance.Application.Interfaces.Identity;

public interface IUserIdentityManager
{
    Task<CreateUserResultDto> CreateUserAsync(CreateUserDto dto);
}
