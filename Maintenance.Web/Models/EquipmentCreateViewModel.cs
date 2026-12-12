using System.ComponentModel.DataAnnotations;

namespace Maintenance.Web.Models.Equipment
{
    public class EquipmentCreateViewModel
    {
        [Required(ErrorMessage = "نام تجهیز الزامی است.")]
        [StringLength(150, ErrorMessage = "نام تجهیز نباید بیشتر از ۱۵۰ کاراکتر باشد.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "کد اموال الزامی است.")]
        [StringLength(50, ErrorMessage = "کد اموال نباید بیشتر از ۵۰ کاراکتر باشد.")]
        public string AssetCode { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "مدل نباید بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string? Model { get; set; }

        [StringLength(100, ErrorMessage = "شماره سریال نباید بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string? SerialNumber { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "انتخاب دپارتمان الزامی است.")]
        public int DepartmentId { get; set; }
    }
}