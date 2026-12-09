using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class MyRegistrationsModel : PageModel
{
    private readonly Database db;
    public MyRegistrationsModel(Database db){this.db=db;}
    public DataTable registrations=new();
    public string message="";
    public IActionResult OnGet()
    {
        if(HttpContext.Session.GetString("Role")!="Student")return RedirectToPage("Login");
        try
        {
            registrations=db.Select("SELECT r.RegistrationID,e.Title,e.EventDate,e.Venue,r.RegistrationDate FROM dbo.Registrations r JOIN dbo.Events e ON e.EventID=r.EventID WHERE r.StudentID=@sid ORDER BY e.EventDate",new SqlParameter("@sid",HttpContext.Session.GetString("StudentID")!));
        }
        catch(SqlException){message="Could not load your registrations.";}
        return Page();
    }
    public IActionResult OnPostCancel(int id)
    {
        if(HttpContext.Session.GetString("Role")!="Student")return RedirectToPage("Login");
        try
        {
            int n=db.Execute("DELETE FROM dbo.Registrations WHERE RegistrationID=@id AND StudentID=@sid",new SqlParameter("@id",id),new SqlParameter("@sid",HttpContext.Session.GetString("StudentID")!));
            TempData["Message"]=n==0?"Registration not found.":"Registration cancelled.";
        }
        catch(SqlException){TempData["Message"]="Could not cancel registration.";}
        return RedirectToPage();
    }
}
