using Maintenance.Domain.Entities;
using Maintenance.Application.Models;
using Maintenance.Application.Models.DTOs.Equipment;


namespace Maintenance.Application.Interfaces.Services;

public interface IEquipmentService
{
  
    Task<PagedResult<EquipmentListItemDto>> GetAllAsync(
        int pageNumber,
        int pageSize ,
        EquipmentFilter filter);
    Task<Equipment?> GetByIdAsync(int id);

    Task<Equipment?> GetByIdWithMaintenanceDetailsAsync(int id);

    Task<List<Equipment>> GetActiveAsync();
    Task CreateAsync(EquipmentCreateDto dto);

}