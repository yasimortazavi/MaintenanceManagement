namespace Maintenance.Application.Models.DTOs.User;

public class CreateUserResultDto
{
    public bool Succeeded { get; set; }

    public List<string> Errors { get; set; } = new();
}