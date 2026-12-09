using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class RegisterModel : PageModel
{
    private readonly Database db;
    public RegisterModel(Database db){this.db=db;}
    [BindProperty(SupportsGet=true)] public int Id {get;set;}
    public DataRow? ev;
    public DataRow? student;
    public string message="";
    public IActionResult OnGet()
    {
        if(HttpContext.Session.GetString("Role")!="Student") {TempData["Message"]="Log in as a student to register.";return RedirectToPage("Login",new{eventId=Id});}
        try
        {
            var rows=db.Select("SELECT * FROM dbo.EventSummary WHERE EventID=@id",new SqlParameter("@id",Id)).Rows;
            if(rows.Count>0)ev=rows[0];else message="Event not found.";
            var students=db.Select("SELECT StudentID,FullName,Email FROM dbo.Students WHERE StudentID=@student",new SqlParameter("@student",HttpContext.Session.GetString("StudentID")!)).Rows;
            if(students.Count>0)student=students[0];else message="Student account not found.";
        }
        catch(SqlException){message="Could not load the registration details.";}
        return Page();
    }
    public IActionResult OnPost()
    {
        if(HttpContext.Session.GetString("Role")!="Student")return RedirectToPage("Login",new{eventId=Id});
        string sid=HttpContext.Session.GetString("StudentID")!;
        if(!ModelState.IsValid || Id<=0){TempData["Message"]="Invalid event.";return RedirectToPage("Index");}
        try
        {
            using var con=db.Open();using var tx=con.BeginTransaction();
            // The event lock prevents two registrations claiming the last place.
            using var check=new SqlCommand("SELECT Capacity,EventDate FROM dbo.Events WITH (UPDLOCK,HOLDLOCK) WHERE EventID=@id",con,tx);
            check.Parameters.AddWithValue("@id",Id);
            int capacity=0;DateTime date=DateTime.MinValue;
            using(var reader=check.ExecuteReader()){if(reader.Read()){capacity=reader.GetInt32(0);date=reader.GetDateTime(1);}}
            if(capacity==0 || date<=DateTime.Now){tx.Rollback();TempData["Message"]="Event missing or already past.";return RedirectToPage("Index");}
            using var duplicate=new SqlCommand("SELECT COUNT(*) FROM dbo.Registrations WHERE EventID=@id AND StudentID=@sid",con,tx);
            duplicate.Parameters.AddWithValue("@id",Id);duplicate.Parameters.AddWithValue("@sid",sid);
            if((int)duplicate.ExecuteScalar()!>0){tx.Rollback();TempData["Message"]="You are already registered for this event.";return RedirectToPage(new{id=Id});}
            using var count=new SqlCommand("SELECT COUNT(*) FROM dbo.Registrations WHERE EventID=@id",con,tx);
            count.Parameters.AddWithValue("@id",Id);
            if((int)count.ExecuteScalar()!>=capacity){tx.Rollback();TempData["Message"]="This event is full.";return RedirectToPage(new{id=Id});}
            using var cmd=new SqlCommand("INSERT dbo.Registrations(StudentID,EventID) VALUES(@sid,@id)",con,tx);
            cmd.Parameters.AddWithValue("@sid",sid);cmd.Parameters.AddWithValue("@id",Id);cmd.ExecuteNonQuery();tx.Commit();
            TempData["Message"]="Registration successful.";return RedirectToPage("MyRegistrations");
        }
        catch(SqlException){TempData["Message"]="Could not register for this event.";return RedirectToPage(new{id=Id});}
    }
}
