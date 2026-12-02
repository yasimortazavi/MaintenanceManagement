using Maintenance.Domain.Entities;
using Maintenance.Application.Models;


namespace Maintenance.Application.Interfaces.Services;

public interface IEquipmentService
{
  
    Task<PagedResult<Equipment>> GetAllAsync(
        int pageNumber,
        int pageSize ,
        EquipmentFilter filter);
    Task<Equipment?> GetByIdAsync(int id);

    Task<Equipment?> GetByIdWithMaintenanceDetailsAsync(int id);

    Task<List<Equipment>> GetActiveAsync();
}