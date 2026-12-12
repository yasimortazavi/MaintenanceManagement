
namespace Maintenance.Web.Models.Equipment
{
    public class EquipmentCreateViewModel
    {
        public string Name { get; set; } = string.Empty;

        public string AssetCode { get; set; } = string.Empty;

        public string? Model { get; set; }

        public string? SerialNumber { get; set; }

        public int DepartmentId { get; set; }
    }
}
