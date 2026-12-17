namespace Maintenance.Application.Users;

public interface IUserService
{
    Task CreateUserAsync(CreateUserDto dto);
}