using FluentValidation;
using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Models;
using Maintenance.Application.Models.DTOs.Equipment;
using Maintenance.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Maintenance.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly IValidator<EquipmentCreateDto> _validator;
    private readonly ILogger<EquipmentService> _logger;

    public EquipmentService(
      IEquipmentRepository equipmentRepository,
      IValidator<EquipmentCreateDto> validator,
      ILogger<EquipmentService> logger)
    {
        _equipmentRepository = equipmentRepository;
        _validator = validator;
        _logger = logger;
    }
    public async Task<PagedResult<EquipmentListItemDto>> GetAllAsync(
        int pageNumber,
        int pageSize,
        EquipmentFilter filter)
    {
        return await _equipmentRepository.GetAllAsync(
            pageNumber,
            pageSize,
            filter);
    }


    public async Task<Equipment?> GetByIdAsync(int id)
    {
        var equipment = await _equipmentRepository.GetByIdAsync(id);

        if (equipment == null)
        {
            _logger.LogWarning(
                "Equipment with ID {EquipmentId} was not found.",
                id);
        }

        return equipment;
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

        _logger.LogInformation(
            "تجهیز با کد اموال {AssetCode} با موفقیت ایجاد شد.",
            equipment.AssetCode);
    }

}