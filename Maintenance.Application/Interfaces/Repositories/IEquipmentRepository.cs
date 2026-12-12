using Maintenance.Application.Models;
using Maintenance.Application.Models.DTOs.Equipment;
using Maintenance.Domain.Entities;


namespace Maintenance.Application.Interfaces.Repositories;

public interface IEquipmentRepository
{
   
    Task<PagedResult<EquipmentListItemDto>> GetAllAsync(
        int pageNumber,
        int pageSize ,
        EquipmentFilter filter);

    Task<Equipment?> GetByIdAsync(int id);

    Task<Equipment?> GetByIdWithMaintenanceDetailsAsync(int id);

    Task<List<Equipment>> GetActiveAsync();
    Task AddAsync(Equipment equipment);

}