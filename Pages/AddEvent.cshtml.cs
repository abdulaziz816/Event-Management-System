using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class AddEventModel : PageModel
{
    private readonly Database db;
    private readonly IMemoryCache cache;
    public AddEventModel(Database db, IMemoryCache cache) {this.db=db;this.cache=cache;}
    [BindProperty, Required, StringLength(100,MinimumLength=3)] public string Title {get;set;}="";
    [BindProperty, Required, RegularExpression("^(Workshop|Seminar|Sports|Social)$")] public string Category {get;set;}="Workshop";
    [BindProperty, Required] public DateTime? EventDate {get;set;}=DateTime.Now.AddDays(7);
    [BindProperty, Required, StringLength(100)] public string Venue {get;set;}="";
    [BindProperty, Range(1,500)] public int Capacity {get;set;}=20;
    public string message="";
    public IActionResult OnGet() { return HttpContext.Session.GetString("Role")=="Organizer" ? Page() : RedirectToPage("Login"); }
    public IActionResult OnPost()
    {
        if (HttpContext.Session.GetString("Role")!="Organizer") return RedirectToPage("Login");
        if (EventDate.HasValue && EventDate.Value<=DateTime.Now) ModelState.AddModelError(nameof(EventDate),"Enter a future date.");
        if (!ModelState.IsValid) return Page();
        try
        {
            db.Execute("INSERT dbo.Events(Title,Category,EventDate,Venue,Capacity) VALUES(@title,@category,@date,@venue,@capacity)",new SqlParameter("@title",Title.Trim()),new SqlParameter("@category",Category),new SqlParameter("@date",EventDate!.Value),new SqlParameter("@venue",Venue.Trim()),new SqlParameter("@capacity",Capacity));
            cache.Remove("eventCount");
            TempData["Message"]="Event added successfully.";
            return RedirectToPage("Index");
        }
        catch(SqlException) {message="Could not save the event. Check the details and database connection.";return Page();}
    }
}
