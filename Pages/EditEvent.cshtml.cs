using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class EditEventModel : PageModel
{
    private readonly Database db;
    public EditEventModel(Database db) {this.db=db;}
    [BindProperty(SupportsGet=true)] public int Id {get;set;}
    [BindProperty, Required, StringLength(100,MinimumLength=3)] public string Title {get;set;}="";
    [BindProperty, Required, RegularExpression("^(Workshop|Seminar|Sports|Social)$")] public string Category {get;set;}="Workshop";
    [BindProperty, Required] public DateTime? EventDate {get;set;}=DateTime.Now.AddDays(7);
    [BindProperty, Required, StringLength(100)] public string Venue {get;set;}="";
    [BindProperty, Range(1,500)] public int Capacity {get;set;}=20;
    public string message="";
    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("Role")!="Organizer") return RedirectToPage("Login");
        try
        {
            var rows=db.Select("SELECT * FROM dbo.Events WHERE EventID=@id",new SqlParameter("@id",Id)).Rows;
            if(rows.Count==0){TempData["Message"]="Event not found.";return RedirectToPage("Index");}
            var e=rows[0];Title=(string)e["Title"];Category=(string)e["Category"];EventDate=(DateTime)e["EventDate"];Venue=(string)e["Venue"];Capacity=(int)e["Capacity"];
        }
        catch(SqlException){TempData["Message"]="Could not load event.";return RedirectToPage("Index");}
        return Page();
    }
    public IActionResult OnPost()
    {
        if (HttpContext.Session.GetString("Role")!="Organizer") return RedirectToPage("Login");
        if (EventDate.HasValue && EventDate.Value<=DateTime.Now) ModelState.AddModelError(nameof(EventDate),"Enter a future date.");
        if (!ModelState.IsValid) return Page();
        try
        {
            // Lock the event while checking capacity and updating it.
            using var con=db.Open(); using var tx=con.BeginTransaction();
            using var locked=new SqlCommand("SELECT Capacity FROM dbo.Events WITH (UPDLOCK,HOLDLOCK) WHERE EventID=@id",con,tx);
            locked.Parameters.AddWithValue("@id",Id);
            if(locked.ExecuteScalar()==null){tx.Rollback();TempData["Message"]="Event not found.";return RedirectToPage("Index");}
            using var count=new SqlCommand("SELECT COUNT(*) FROM dbo.Registrations WHERE EventID=@id",con,tx);
            count.Parameters.AddWithValue("@id",Id);
            if((int)count.ExecuteScalar()!>Capacity){tx.Rollback();message="Capacity cannot be below the number already registered.";return Page();}
            using var cmd=new SqlCommand("UPDATE dbo.Events SET Title=@title,Category=@category,EventDate=@date,Venue=@venue,Capacity=@capacity WHERE EventID=@id",con,tx);
            cmd.Parameters.AddRange(new SqlParameter[]{new SqlParameter("@title",Title.Trim()),new SqlParameter("@category",Category),new SqlParameter("@date",EventDate!.Value),new SqlParameter("@venue",Venue.Trim()),new SqlParameter("@capacity",Capacity),new SqlParameter("@id",Id)});
            cmd.ExecuteNonQuery();tx.Commit();TempData["Message"]="Event updated successfully.";return RedirectToPage("Index");
        }
        catch(SqlException){message="Could not update the event.";return Page();}
    }
}
