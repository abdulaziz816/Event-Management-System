using System.Collections.Specialized;
using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace Campus.Models;

// The remote site keeps the API session cookie on the server for this student.
public class EventsClient
{
    private const string url = "http://localhost:5050/api/";
    private readonly ISession session;
    public EventsClient(ISession current) { session = current; }

    private Result Send(string path, string method, NameValueCollection data)
    {
        try
        {
            using (var wb = new WebClient())
            {
                wb.Encoding = Encoding.UTF8;
                string cookie = session.GetString("ApiCookie");
                if (cookie != null) wb.Headers["Cookie"] = cookie;
                string json;
                if (method == "GET")
                {
                    wb.QueryString = data;
                    json = wb.DownloadString(url + path);
                }
                else
                {
                    byte[] reply = wb.UploadValues(url + path, method, data);
                    json = Encoding.UTF8.GetString(reply);
                }
                if (path == "login" && wb.ResponseHeaders["Set-Cookie"] != null)
                    session.SetString("ApiCookie", wb.ResponseHeaders["Set-Cookie"].Split(';')[0]);
                return JsonConvert.DeserializeObject<Result>(json);
            }
        }
        catch (WebException)
        {
            return new Result { Message = "Cannot reach the API. Check the Campus site on port 5050." };
        }
    }

    public Result Login(LoginForm form)
    {
        return Send("login", "POST", new NameValueCollection {
            { "Username", form.Username }, { "Password", form.Password }
        });
    }

    public Result CreateAccount(Signup form)
    {
        return Send("signup", "POST", new NameValueCollection {
            { "StudentID", form.StudentID }, { "FullName", form.FullName }, { "Email", form.Email },
            { "Phone", form.Phone }, { "Username", form.Username }, { "Password", form.Password }
        });
    }

    public void Logout() { Send("logout", "POST", new NameValueCollection()); }

    public Result Search(string q, bool mine)
    {
        return Send("events", "GET", new NameValueCollection {
            { "q", q ?? "" }, { "mine", mine.ToString() }
        });
    }

    public Result SaveBooking(int eventID, int id)
    {
        var data = new NameValueCollection { { "eventID", eventID.ToString() } };
        if (id == 0) return Send("registrations", "POST", data);
        return Send("registrations/" + id, "PUT", data);
    }

    public Result Cancel(int id)
    {
        return Send("registrations/" + id, "DELETE", new NameValueCollection());
    }
}
