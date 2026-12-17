
using System.ComponentModel.DataAnnotations;

namespace Maintenance.Web.Models.ViewModels;

public class CreateUserViewModel
{
    [Required(ErrorMessage = "نام کاربری الزامی است.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "نام کاربری باید بین ۳ تا ۵۰ کاراکتر باشد.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل الزامی است.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز عبور الزامی است.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password),
        ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "انتخاب نقش الزامی است.")]
    public string Role { get; set; } = string.Empty;
}
