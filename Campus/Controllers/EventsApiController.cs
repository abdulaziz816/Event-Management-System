using Campus.Models;
using Microsoft.AspNetCore.Mvc;

namespace Campus.Controllers;

[Route("api")]
public class EventsApiController : ControllerBase
{
    private readonly CampusContext db;
    public EventsApiController(CampusContext context) { db = context; }
    private string StudentID => HttpContext.Session.GetString("StudentID");
    private Result SignInRequired() { return new Result { Message = "Check your student login or sign in again." }; }

    [HttpPost("login")]
    public Result Login(LoginForm form)
    {
        HttpContext.Session.Clear();
        if (!ModelState.IsValid) return SignInRequired();
        var user = db.Login(form);
        if (user == null || user.Role != "Student") return SignInRequired();
        HttpContext.Session.SetString("StudentID", user.StudentID);
        return new Result { Success = true };
    }

    [HttpPost("signup")]
    public Result Signup(Signup form)
    {
        if (!ModelState.IsValid) return new Result { Message = "Check your account details." };
        return db.CreateAccount(form);
    }

    [HttpPost("logout")]
    public Result Logout()
    {
        HttpContext.Session.Clear();
        return new Result { Success = true };
    }

    [HttpGet("events")]
    public Result Search(string q, bool mine)
    {
        if (StudentID == null) return SignInRequired();
        return db.Search(StudentID, q, mine);
    }

    [HttpPost("registrations")]
    public Result Register(int eventID)
    {
        if (StudentID == null) return SignInRequired();
        return db.SaveBooking(StudentID, eventID, 0);
    }

    [HttpPut("registrations/{id}")]
    public Result Change(int id, int eventID)
    {
        if (StudentID == null) return SignInRequired();
        if (id <= 0) return new Result { Message = "Invalid registration." };
        return db.SaveBooking(StudentID, eventID, id);
    }

    [HttpDelete("registrations/{id}")]
    public Result Cancel(int id)
    {
        if (StudentID == null) return SignInRequired();
        return db.Cancel(StudentID, id);
    }
}
