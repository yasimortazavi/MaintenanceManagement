
using FluentValidation;
using Maintenance.Application.Models.DTOs.Equipment;

namespace Maintenance.Application.Validators.Equipment
{
    public class EquipmentCreateDtoValidator
        : AbstractValidator<EquipmentCreateDto>
    {
        public EquipmentCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("نام تجهیز الزامی است.")
                .MaximumLength(150)
                .WithMessage("نام تجهیز نباید بیشتر از ۱۵۰ کاراکتر باشد.");

            RuleFor(x => x.AssetCode)
                .NotEmpty()
                .WithMessage("کد اموال الزامی است.")
                .MaximumLength(50)
                .WithMessage("کد اموال نباید بیشتر از ۵۰ کاراکتر باشد.");

            RuleFor(x => x.Model)
                .MaximumLength(100)
                .WithMessage("مدل نباید بیشتر از ۱۰۰ کاراکتر باشد.");

            RuleFor(x => x.SerialNumber)
                .MaximumLength(100)
                .WithMessage("شماره سریال نباید بیشتر از ۱۰۰ کاراکتر باشد.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0)
                .WithMessage("انتخاب دپارتمان الزامی است.");
        }
    }
}
