using FluentValidation;
using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Models;
using Maintenance.Application.Models.DTOs.Equipment;
using Maintenance.Domain.Entities;

namespace Maintenance.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly IValidator<EquipmentCreateDto> _validator;

    public EquipmentService(
        IEquipmentRepository equipmentRepository,
        IValidator<EquipmentCreateDto> validator)
    {
        _equipmentRepository = equipmentRepository;
        _validator = validator;
    }

    public Task<PagedResult<EquipmentListItemDto>> GetAllAsync(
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


    public async Task CreateAsync(EquipmentCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);
        var equipment = new Equipment
        {
            Name = dto.Name,
            AssetCode = dto.AssetCode,
            Model = dto.Model,
            SerialNumber = dto.SerialNumber,
            DepartmentId = dto.DepartmentId
        };

        await _equipmentRepository.AddAsync(equipment);
    }

}