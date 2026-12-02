using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Models;
using Maintenance.Domain.Entities;

namespace Maintenance.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _equipmentRepository;

    public EquipmentService(IEquipmentRepository equipmentRepository)
    {
        _equipmentRepository = equipmentRepository;
    }


    public Task<PagedResult<Equipment>> GetAllAsync(
        int pageNumber,
        int pageSize ,
        EquipmentFilter filter)
    {
        return _equipmentRepository.GetAllAsync(
            pageNumber,
            pageSize ,
            filter);
    }


    public async Task<Equipment?> GetByIdAsync(int id)
    {
        return await _equipmentRepository.GetByIdAsync(id);
    }

    public Task<Equipment?> GetByIdWithMaintenanceDetailsAsync(int id)
    {
        return _equipmentRepository.GetByIdWithMaintenanceDetailsAsync(id);
    }


    public Task<List<Equipment>> GetActiveAsync()
    {
        return _equipmentRepository.GetActiveAsync();
    }


}