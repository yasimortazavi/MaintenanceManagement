
namespace Maintenance.Application.Models.DTOs.Equipment
{
    public class EquipmentListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
