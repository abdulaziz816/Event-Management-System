using Campus.Models;
using Microsoft.AspNetCore.Mvc;
namespace Campus.Controllers;

public class StudentController : Controller
{
    private readonly CampusContext db;
    public StudentController(CampusContext context) { db = context; }
    private string StudentID => HttpContext.Session.GetString("StudentID");

    public IActionResult Search(string q)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        ViewBag.Query = q;
        return View(db.Search(StudentID, q, false));
    }

    public IActionResult Mine()
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        return View(db.Search(StudentID, null, true));
    }

    private IActionResult Finish(Result result)
    {
        TempData["Notice"] = result.Message;
        if (result.Success) return RedirectToAction("Mine");
        return RedirectToAction("Search");
    }

    public IActionResult Register(int id)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        var item = db.Search(StudentID, null, false).Events.SingleOrDefault(e => e.EventID == id);
        if (item == null) return RedirectToAction("Search");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(int id, bool confirm)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        if (!confirm) return RedirectToAction("Search");
        return Finish(db.SaveBooking(StudentID, id, 0));
    }

    public IActionResult Change(int id)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        var rows = db.Search(StudentID, null, false).Events;
        var current = rows.SingleOrDefault(e => e.RegistrationID == id && id > 0);
        if (current == null) return RedirectToAction("Mine");
        ViewBag.Current = current;
        return View(rows.Where(e => e.RegistrationID == 0 && e.PlacesLeft > 0 && e.EventDate > DateTime.Now).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Change(int id, int eventID)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        if (id <= 0 || eventID <= 0) return RedirectToAction("Mine");
        return Finish(db.SaveBooking(StudentID, eventID, id));
    }

    public IActionResult Cancel(int id)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        var item = db.Search(StudentID, null, true).Events.SingleOrDefault(e => e.RegistrationID == id);
        if (item == null) return RedirectToAction("Mine");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Cancel(int id, bool confirm)
    {
        if (StudentID == null) return RedirectToAction("Login", "Account");
        if (!confirm) return RedirectToAction("Mine");
        return Finish(db.Cancel(StudentID, id));
    }
}
