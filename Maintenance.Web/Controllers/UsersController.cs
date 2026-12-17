
using Maintenance.Application.Users;
using Maintenance.Application.Users.DTOs;
using Maintenance.Application.Users.Interfaces;
using Maintenance.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Maintenance.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        LoadRoles();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadRoles();
            return View(model);
        }

        var dto = new CreateUserDto
        {
            UserName = model.UserName,
            Email = model.Email,
            Password = model.Password,
            Role = model.Role
        };

        var result = await _userService.CreateUserAsync(dto);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            LoadRoles();
            return View(model);
        }

        TempData["SuccessMessage"] = "کاربر با موفقیت ایجاد شد.";

        return RedirectToAction(nameof(Create));
    }

    private void LoadRoles()
    {
        ViewBag.Roles = new List<SelectListItem>
        {
            new SelectListItem("کاربر عادی", "User"),
            new SelectListItem("مدیر سیستم", "Admin")
        };
    }
}
