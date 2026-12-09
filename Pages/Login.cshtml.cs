using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class LoginModel : PageModel
{
    private readonly Database db;
    public LoginModel(Database db){this.db=db;}
    [BindProperty,Required,StringLength(40)] public string Username {get;set;}="";
    [BindProperty,Required,StringLength(128)] public string Password {get;set;}="";
    [BindProperty(SupportsGet=true)] public int EventId {get;set;}
    public string message="";
    public IActionResult OnPost()
    {
        if(!ModelState.IsValid) return Page();
        try
        {
            var rows=db.Select("SELECT UserID,Username,PasswordHash,PasswordSalt,Role,StudentID FROM dbo.Users WHERE Username=@name",new SqlParameter("@name",Username.Trim())).Rows;
            if(rows.Count==0 || !Passwords.Verify(Password,(byte[])rows[0]["PasswordSalt"],(byte[])rows[0]["PasswordHash"]))
            {message="Incorrect username or password.";return Page();}
            var user=rows[0];
            HttpContext.Session.Clear();
            HttpContext.Session.SetString("Username",(string)user["Username"]);
            HttpContext.Session.SetString("Role",(string)user["Role"]);
            if(user["StudentID"]!=DBNull.Value) HttpContext.Session.SetString("StudentID",(string)user["StudentID"]);
            TempData["Message"]="Logged in successfully.";
            if(EventId>0 && (string)user["Role"]=="Student") return RedirectToPage("Register",new{id=EventId});
            return RedirectToPage("Index");
        }
        catch(SqlException){message="Could not log in. Check the database connection.";return Page();}
    }
    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();TempData["Message"]="Logged out.";return RedirectToPage("Index");
    }
}
