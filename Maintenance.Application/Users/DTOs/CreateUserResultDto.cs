namespace Maintenance.Application.Users.DTOs;

public class CreateUserResultDto
{
    public bool Succeeded { get; set; }

    public List<string> Errors { get; set; } = new();
}