using Maintenance.Application.Models;
using Maintenance.Domain.Entities;


namespace Maintenance.Application.Interfaces.Repositories;

public interface IEquipmentRepository
{
   
    Task<PagedResult<Equipment>> GetAllAsync(
        int pageNumber,
        int pageSize ,
        EquipmentFilter filter);

    Task<Equipment?> GetByIdAsync(int id);

    Task<Equipment?> GetByIdWithMaintenanceDetailsAsync(int id);

    Task<List<Equipment>> GetActiveAsync();
}