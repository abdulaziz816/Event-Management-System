using Campus.Models;
using Microsoft.AspNetCore.Mvc;
namespace Campus.Controllers;

public class AccountController : Controller
{
    private readonly CampusContext db;
    public AccountController(CampusContext context) { db = context; }

    public IActionResult Login() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(LoginForm form)
    {
        if (!ModelState.IsValid) return View(form);
        HttpContext.Session.Clear();
        var user = db.Login(form);
        if (user == null)
        {
            ModelState.AddModelError("", "Check your username and password.");
            return View(form);
        }
        HttpContext.Session.SetString("Role", user.Role);
        if (user.Role == "Student") HttpContext.Session.SetString("StudentID", user.StudentID);
        return RedirectToAction("Search", user.Role);
    }

    public IActionResult CreateAccount() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CreateAccount(Signup form)
    {
        if (!ModelState.IsValid) return View(form);
        var result = db.CreateAccount(form);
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
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
