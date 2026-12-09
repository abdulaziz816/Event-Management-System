using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class IndexModel : PageModel
{
    private readonly Database db;
    private readonly IMemoryCache cache;
    private readonly ApplicationState state;
    public DataTable events = new();
    public string message = "";
    public string category = "All";
    public int visits, totalEvents;
    public IndexModel(Database db, IMemoryCache cache, ApplicationState state)
    { this.db=db; this.cache=cache; this.state=state; }
    public void OnGet()
    {
        visits=state.CountVisit();
        category=Request.Cookies["eventCategory"] ?? "All";
        if (!new[]{"All","Workshop","Seminar","Sports","Social"}.Contains(category)) category="All";
        try
        {
            events=db.Select("SELECT * FROM dbo.EventSummary ORDER BY EventDate");
            totalEvents=cache.GetOrCreate("eventCount", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow=TimeSpan.FromMinutes(2);
                return Convert.ToInt32(db.Select("SELECT COUNT(*) FROM dbo.Events").Rows[0][0]);
            });
        }
        catch (SqlException) { message="Could not connect to the event database. Check the SQL Server setup."; }
    }
    public IActionResult OnPostDelete(int id)
    {
        if (HttpContext.Session.GetString("Role")!="Organizer") return RedirectToPage("Login");
        try
        {
            int n=db.Execute("DELETE FROM dbo.Events WHERE EventID=@id",new SqlParameter("@id",id));
            cache.Remove("eventCount");
            TempData["Message"]=n==0?"Event not found.":"Event and its registrations deleted.";
        }
        catch (SqlException) { TempData["Message"]="Could not delete the event."; }
        return RedirectToPage();
    }
    public IActionResult OnPostPreference(string category)
    {
        if (ModelState.IsValid && new[]{"All","Workshop","Seminar","Sports","Social"}.Contains(category))
            Response.Cookies.Append("eventCategory",category,new CookieOptions{Expires=DateTimeOffset.UtcNow.AddDays(30),HttpOnly=true,SameSite=SameSiteMode.Lax,IsEssential=true,Secure=Request.IsHttps});
        return RedirectToPage();
    }
}
