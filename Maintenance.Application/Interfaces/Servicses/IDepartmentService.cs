
using Maintenance.Domain.Entities;

namespace Maintenance.Application.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetActiveAsync();
    }
}
