using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class AttendeesModel : PageModel
{
    private readonly Database db;
    public AttendeesModel(Database db){this.db=db;}
    public DataTable events=new(), attendees=new();
    [BindProperty(SupportsGet=true)] public int Id {get;set;}
    [BindProperty(SupportsGet=true)] public bool ShowEmails {get;set;}
    public string message="";
    public IActionResult OnGet()
    {
        if(HttpContext.Session.GetString("Role")!="Organizer")return RedirectToPage("Login");
        try
        {
            events=db.Select("SELECT EventID,Title FROM dbo.Events ORDER BY Title");
            if(!ModelState.IsValid || Id<0){message="Select a valid event.";return Page();}
            if(Id>0)
            {
                if(!events.AsEnumerable().Any(r=>(int)r["EventID"]==Id)){message="Event not found.";return Page();}
                attendees=db.Select("SELECT r.RegistrationID,s.StudentID,s.FullName,s.Email,r.RegistrationDate FROM dbo.Registrations r JOIN dbo.Students s ON r.StudentID=s.StudentID WHERE r.EventID=@id ORDER BY r.RegistrationDate",new SqlParameter("@id",Id));
            }
        }
        catch(SqlException){message="Could not load attendees.";}
        return Page();
    }
}
