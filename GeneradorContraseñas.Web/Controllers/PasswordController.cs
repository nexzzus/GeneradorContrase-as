using GeneradorContraseñas.Web.Models;
using GeneradorContraseñas.Web.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GeneradorContraseñas.Web.Controllers;

public class PasswordController : Controller
{
    private readonly IPasswordService  _passwordService;

    public PasswordController(IPasswordService passwordService)
    {
        _passwordService = passwordService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new PasswordModel());
    }

    [HttpPost]
    public IActionResult Index(PasswordModel model)
    {
        if (ModelState.IsValid)
        {
            return View(model);
        }

        var response = _passwordService.GeneratePassword(model);
        return View(response);
    }
}