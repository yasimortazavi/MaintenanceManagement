using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Models;
using Maintenance.Application.Models.DTOs.Equipment;
using Maintenance.Web.Models.Equipment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Maintenance.Web.Controllers
{
    public class EquipmentsController : Controller
    {

        private readonly IEquipmentService _equipmentService;
        private readonly IDepartmentService _departmentService;

        public EquipmentsController(
            IEquipmentService equipmentService,
            IDepartmentService departmentService)
        {
            _equipmentService = equipmentService;
            _departmentService = departmentService;
        }




        public async Task<IActionResult> Index(
            int pageNumber = 1,
            string? searchTerm = null,
            bool? isActive = null)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            int pageSize = 5;

            var filter = new EquipmentFilter
            {
                SearchTerm = searchTerm,
                IsActive = isActive
            };

            var equipments = await _equipmentService.GetAllAsync(
                pageNumber,
                pageSize,
                filter);

            if (equipments.TotalPages > 0 &&
                pageNumber > equipments.TotalPages)
            {
                pageNumber = equipments.TotalPages;

                equipments = await _equipmentService.GetAllAsync(
                    pageNumber,
                    pageSize,
                    filter);
            }

            return View(equipments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();

            return View(new EquipmentCreateViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm, Bind(Prefix = "")] EquipmentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync();
                return View(model);
            }

            var dto = new EquipmentCreateDto
            {
                Name = model.Name,
                AssetCode = model.AssetCode,
                Model = model.Model,
                SerialNumber = model.SerialNumber,
                DepartmentId = model.DepartmentId
            };

            try
            {
                await _equipmentService.CreateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (FluentValidation.ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                await LoadDepartmentsAsync();
                return View(model);
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            var equipment = await _equipmentService.GetByIdAsync(id);

            if (equipment == null)
                return NotFound();

            return View(equipment);
        }

        public async Task<IActionResult> MaintenanceDetails(int id)
        {
            var equipment = await _equipmentService
                .GetByIdWithMaintenanceDetailsAsync(id);

            if (equipment == null)
                return NotFound();

            return View(equipment);
        }


        public async Task<IActionResult> Active()
        {
            var equipments = await _equipmentService.GetActiveAsync();

            return View(equipments);
        }

        private async Task LoadDepartmentsAsync()
        {
            var departments = await _departmentService.GetActiveAsync();

            ViewBag.DepartmentsData = departments;
        }


    }
}
