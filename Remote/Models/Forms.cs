using System.ComponentModel.DataAnnotations;
namespace Campus.Models;

public class LoginForm
{
    [Required, StringLength(40)]
    public string Username { get; set; }
    [Required, StringLength(128)]
    public string Password { get; set; }
}

public class Signup
{
    [Required, RegularExpression("^[0-9]{6}$", ErrorMessage = "Enter a six-digit student ID.")]
    public string StudentID { get; set; }
    [Required, StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; }
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; }
    [Required, RegularExpression("^[0-9]{8,15}$", ErrorMessage = "Enter 8 to 15 digits for the phone number.")]
    public string Phone { get; set; }
    [Required, StringLength(40, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9_]+$")]
    public string Username { get; set; }
    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; }
}

public class Listing
{
    public int EventID { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public DateTime EventDate { get; set; }
    public string Venue { get; set; }
    public int Capacity { get; set; }
    public int PlacesLeft { get; set; }
    public int RegistrationID { get; set; }
}

public class Result
{
    public string Message { get; set; }
    public bool Success { get; set; }
    public List<Listing> Events { get; set; } = new List<Listing>();
}
