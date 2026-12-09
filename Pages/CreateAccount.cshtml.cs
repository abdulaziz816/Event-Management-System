using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
namespace WebProposal_Part1.Pages;

public class CreateAccountModel : PageModel
{
    private readonly Database db;
    public CreateAccountModel(Database db){this.db=db;}
    [BindProperty,Required,RegularExpression("^[0-9]{6}$")] public string StudentID {get;set;}="";
    [BindProperty,Required,StringLength(100,MinimumLength=3)] public string FullName {get;set;}="";
    [BindProperty,Required,EmailAddress,StringLength(100)] public string Email {get;set;}="";
    [BindProperty,Required,RegularExpression("^[0-9]{8,15}$")] public string Phone {get;set;}="";
    [BindProperty,Required,StringLength(40,MinimumLength=3),RegularExpression("^[a-zA-Z0-9_]+$")] public string Username {get;set;}="";
    [BindProperty,Required,StringLength(128,MinimumLength=8)] public string Password {get;set;}="";
    public string message="";
    public IActionResult OnPost()
    {
        if(!ModelState.IsValid)return Page();
        try
        {
            using var con=db.Open();using var tx=con.BeginTransaction();
            using var student=new SqlCommand("INSERT dbo.Students(StudentID,FullName,Email) VALUES(@id,@name,@email)",con,tx);
            student.Parameters.AddWithValue("@id",StudentID);student.Parameters.AddWithValue("@name",FullName.Trim());student.Parameters.AddWithValue("@email",Email.Trim());student.ExecuteNonQuery();
            byte[] salt=System.Security.Cryptography.RandomNumberGenerator.GetBytes(16);
            using var account=new SqlCommand("INSERT dbo.Users(Username,PasswordHash,PasswordSalt,Email,Phone,StudentID) VALUES(@username,@hash,@salt,@email,@phone,@id)",con,tx);
            account.Parameters.AddWithValue("@username",Username);account.Parameters.AddWithValue("@hash",Passwords.Hash(Password,salt));account.Parameters.AddWithValue("@salt",salt);account.Parameters.AddWithValue("@email",Email.Trim());account.Parameters.AddWithValue("@phone",Phone);account.Parameters.AddWithValue("@id",StudentID);
            account.ExecuteNonQuery();tx.Commit();TempData["Message"]="Account created. You can now log in.";return RedirectToPage("Login");
        }
        catch(SqlException ex){message=ex.Number==2601 || ex.Number==2627?"Student ID, username or email already exists.":"Could not create the account. Check your details.";return Page();}
    }
}
