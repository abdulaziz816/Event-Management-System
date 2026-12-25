using Microsoft.EntityFrameworkCore;
namespace Campus.Models;

public class CampusContext : DbContext
{
    public CampusContext(DbContextOptions<CampusContext> options) : base(options) { }
    public DbSet<Student> Students { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    public User Login(LoginForm form)
    {
        var user = Users.SingleOrDefault(u => u.Username == form.Username);
        if (user == null || !Passwords.Verify(form.Password, user.PasswordSalt, user.PasswordHash))
            return null;
        return user;
    }

    public Result CreateAccount(Signup form)
    {
        if (Students.Any(s => s.StudentID == form.StudentID || s.Email == form.Email)
            || Users.Any(u => u.Username == form.Username || u.Email == form.Email))
            return new Result { Message = "That student ID, username or email is already in use." };

        var student = new Student { StudentID = form.StudentID, FullName = form.FullName, Email = form.Email };
        byte[] salt = System.Security.Cryptography.RandomNumberGenerator.GetBytes(16);
        Users.Add(new User {
            Username = form.Username, Email = form.Email, Phone = form.Phone, Role = "Student",
            PasswordSalt = salt, PasswordHash = Passwords.Hash(form.Password, salt), Student = student
        });
        SaveChanges();
        return new Result { Success = true, Message = "Account created. Sign in to continue." };
    }

    // Both websites use these rules. A registration number of zero means no booking.
    public Result Search(string studentID, string q, bool mine)
    {
        if (q != null && q.Length > 100)
            return new Result { Message = "Use up to 100 characters." };
        var rows = from e in Events
                   where q == null || e.Title.Contains(q) || e.Venue.Contains(q) || e.Category.Contains(q)
                   orderby e.EventDate, e.EventID
                   select new Listing {
                       EventID = e.EventID, Title = e.Title, Category = e.Category,
                       EventDate = e.EventDate, Venue = e.Venue, Capacity = e.Capacity,
                       PlacesLeft = e.Capacity - Registrations.Count(r => r.EventID == e.EventID),
                       RegistrationID = Registrations.Where(r => r.EventID == e.EventID && r.StudentID == studentID)
                                                     .Select(r => r.RegistrationID).FirstOrDefault()
                   };
        if (mine) rows = rows.Where(e => e.RegistrationID > 0);
        return new Result { Success = true, Events = rows.ToList() };
    }

    public Result SaveBooking(string studentID, int eventID, int id)
    {
        var item = Events.SingleOrDefault(e => e.EventID == eventID);
        if (item == null || item.EventDate <= DateTime.Now)
            return new Result { Message = "Choose an upcoming event." };
        if (Registrations.Any(r => r.StudentID == studentID && r.EventID == eventID))
            return new Result { Message = "You already registered for this event." };
        if (Registrations.Count(r => r.EventID == eventID) >= item.Capacity)
            return new Result { Message = "This event is full." };

        if (id == 0)
        {
            Registrations.Add(new Registration {
                StudentID = studentID, EventID = eventID, RegistrationDate = DateTime.Now
            });
        }
        else
        {
            var booking = Registrations.SingleOrDefault(r => r.RegistrationID == id && r.StudentID == studentID);
            if (booking == null) return new Result { Message = "Registration not found." };
            booking.EventID = eventID;
        }
        SaveChanges();
        return new Result { Success = true, Message = (id == 0 ? "Registered for " : "Changed to ") + item.Title + "." };
    }

    public Result Cancel(string studentID, int id)
    {
        var booking = Registrations.SingleOrDefault(r => r.RegistrationID == id && r.StudentID == studentID);
        if (booking == null) return new Result { Message = "Registration not found." };
        Registrations.Remove(booking);
        SaveChanges();
        return new Result { Success = true, Message = "Registration cancelled." };
    }
}
