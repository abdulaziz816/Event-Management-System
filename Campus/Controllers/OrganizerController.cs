using Campus.Models;
using Microsoft.AspNetCore.Mvc;

namespace Campus.Controllers;

public class OrganizerController : Controller
{
    private readonly CampusContext db;
    public OrganizerController(CampusContext context) { db = context; }
    private bool Allowed() { return HttpContext.Session.GetString("Role") == "Organizer"; }

    public IActionResult Search(string q)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        ViewBag.Query = q;
        return View(db.Search(null, q, false));
    }

    public IActionResult Add()
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        return View(new Event { EventDate = DateTime.Today.AddDays(1).AddHours(10), Capacity = 20 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(Event item)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        ValidateEvent(item, 0);
        if (!ModelState.IsValid) return View(item);
        item.EventID = 0;
        db.Events.Add(item);
        db.SaveChanges();
        TempData["Notice"] = "Event added.";
        return RedirectToAction("Search");
    }

    private void ValidateEvent(Event item, int count)
    {
        if (item.EventDate <= DateTime.Now)
            ModelState.AddModelError("EventDate", "Choose a future date and time.");
        if (item.Capacity < count)
            ModelState.AddModelError("Capacity", "There are already " + count + " registrations.");
    }

    public IActionResult Edit(int id)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        var item = db.Events.SingleOrDefault(e => e.EventID == id);
        if (item == null) return RedirectToAction("Search");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Event item)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        var current = db.Events.SingleOrDefault(e => e.EventID == id);
        if (current == null) return RedirectToAction("Search");
        ValidateEvent(item, db.Registrations.Count(r => r.EventID == id));
        if (!ModelState.IsValid) return View(item);
        current.Title = item.Title;
        current.Category = item.Category;
        current.EventDate = item.EventDate;
        current.Venue = item.Venue;
        current.Capacity = item.Capacity;
        db.SaveChanges();
        TempData["Notice"] = "Event updated.";
        return RedirectToAction("Search");
    }

    public IActionResult Attendees(int id)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        var item = db.Events.SingleOrDefault(e => e.EventID == id);
        if (item == null) return RedirectToAction("Search");
        ViewBag.Title = item.Title;
        var students = from r in db.Registrations
                       join s in db.Students on r.StudentID equals s.StudentID
                       where r.EventID == id orderby s.FullName select s;
        return View(students.ToList());
    }

    public IActionResult Delete(int id)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        var item = db.Events.SingleOrDefault(e => e.EventID == id);
        if (item == null) return RedirectToAction("Search");
        ViewBag.Count = db.Registrations.Count(r => r.EventID == id);
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id, bool confirm)
    {
        if (!Allowed()) return RedirectToAction("Login", "Account");
        var item = db.Events.SingleOrDefault(e => e.EventID == id);
        if (item != null && confirm)
        {
            db.Events.Remove(item);
            db.SaveChanges();
            TempData["Notice"] = "Event deleted.";
        }
        return RedirectToAction("Search");
    }
}
