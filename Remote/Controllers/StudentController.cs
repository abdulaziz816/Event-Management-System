using Campus.Models;
using Microsoft.AspNetCore.Mvc;
namespace Remote.Controllers;

public class StudentController : Controller
{
    private EventsClient api => new EventsClient(HttpContext.Session);
    private string ApiCookie => HttpContext.Session.GetString("ApiCookie");

    public IActionResult Search(string q)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        ViewBag.Query = q;
        return View(api.Search(q, false));
    }

    public IActionResult Mine()
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        return View(api.Search(null, true));
    }

    private IActionResult Finish(Result result)
    {
        TempData["Notice"] = result.Message;
        if (result.Success) return RedirectToAction("Mine");
        return RedirectToAction("Search");
    }

    public IActionResult Register(int id)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        var item = api.Search(null, false).Events.SingleOrDefault(e => e.EventID == id);
        if (item == null) return RedirectToAction("Search");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(int id, bool confirm)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        if (!confirm) return RedirectToAction("Search");
        return Finish(api.SaveBooking(id, 0));
    }

    public IActionResult Change(int id)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        var rows = api.Search(null, false).Events;
        var current = rows.SingleOrDefault(e => e.RegistrationID == id && id > 0);
        if (current == null) return RedirectToAction("Mine");
        ViewBag.Current = current;
        return View(rows.Where(e => e.RegistrationID == 0 && e.PlacesLeft > 0 && e.EventDate > DateTime.Now).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Change(int id, int eventID)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        if (id <= 0 || eventID <= 0) return RedirectToAction("Mine");
        return Finish(api.SaveBooking(eventID, id));
    }

    public IActionResult Cancel(int id)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        var item = api.Search(null, true).Events.SingleOrDefault(e => e.RegistrationID == id);
        if (item == null) return RedirectToAction("Mine");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Cancel(int id, bool confirm)
    {
        if (ApiCookie == null) return RedirectToAction("Login", "Account");
        if (!confirm) return RedirectToAction("Mine");
        return Finish(api.Cancel(id));
    }
}
