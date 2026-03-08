using Microsoft.AspNetCore.Mvc;
using UserCrudUI.Services;
using UserCrudUI.Models;

namespace UserCrudUI.Controllers;

public class UserController : Controller
{
    private readonly UserService _userService;
    private readonly IHttpClientFactory _httpClientFactory;

    public UserController(UserService userService, IHttpClientFactory httpClientFactory)
    {
        _userService = userService;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetUsersAsync();

        return View(users);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserModel model)
    {
        var result = await _userService.CreateUserAsync(model);

        if (result)
        {
            return RedirectToAction("Index");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _userService.DeleteUserAsync(id);

        if (result)
        {
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var users = await _userService.GetUsersAsync();

        var user = users.FirstOrDefault(x => x.Id == id);

        if (user == null)
        {
            return RedirectToAction("Index");
        }

        var model = new UpdateUserModel
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            IsActive = user.IsActive
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateUserModel model)
    {
        var result = await _userService.UpdateUserAsync(model);

        if (result)
        {
            return RedirectToAction("Index");
        }

        return View(model);
    }
}