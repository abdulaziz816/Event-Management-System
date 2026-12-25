using System.ComponentModel.DataAnnotations;
namespace Campus.Models;

public class Student
{
    public string StudentID { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
}

public class User
{
    public int UserID { get; set; }
    public string Username { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Role { get; set; }
    public string StudentID { get; set; }
    public Student Student { get; set; }
}

public class Event
{
    public int EventID { get; set; }
    [Required, StringLength(100, MinimumLength = 3)]
    public string Title { get; set; }
    [Required, RegularExpression("^(Workshop|Seminar|Sports|Social)$")]
    public string Category { get; set; }
    [Required]
    public DateTime EventDate { get; set; }
    [Required, StringLength(100)]
    public string Venue { get; set; }
    [Range(1, 500)]
    public int Capacity { get; set; }
}

public class Registration
{
    public int RegistrationID { get; set; }
    public string StudentID { get; set; }
    public int EventID { get; set; }
    public DateTime RegistrationDate { get; set; }
}
