using Campus.Models;
using Microsoft.AspNetCore.Mvc;
namespace Remote.Controllers;

public class AccountController : Controller
{
    private EventsClient api => new EventsClient(HttpContext.Session);

    public IActionResult Login() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(LoginForm form)
    {
        if (!ModelState.IsValid) return View(form);
        HttpContext.Session.Clear();
        var user = api.Login(form);
        if (!user.Success)
        {
            ModelState.AddModelError("", user.Message);
            return View(form);
        }
        HttpContext.Session.SetString("Role", "Student");
        return RedirectToAction("Search", "Student");
    }

    public IActionResult CreateAccount() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CreateAccount(Signup form)
    {
        if (!ModelState.IsValid) return View(form);
        var result = api.CreateAccount(form);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            return View(form);
        }
        TempData["Notice"] = result.Message;
        return RedirectToAction("Login");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        api.Logout();
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
