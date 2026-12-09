# Campus Event Management and Registration System — Phase 2
COMP4701 | Fall 2026 | Abdulaziz Junaid (145438) — individual Phase 2 submission

This is the Phase 2 extension of the Phase 1 Razor Pages project. It keeps the Bootstrap and jQuery interface, but stores events, students, registrations and accounts in SQL Server. It uses direct ADO.NET commands with Microsoft.Data.SqlClient, not Entity Framework or MVC controllers.

## Setup (Windows lab PC recommended)
1. Install the .NET 10 SDK and SQL Server (LocalDB or SQL Server Express/Developer) plus SQL Server Management Studio (SSMS), or use a lab computer with these already installed. Internet access is needed for the first NuGet restore.
2. In SSMS connect to `(localdb)\MSSQLLocalDB` (the default connection in appsettings.json), open `Database/Setup.sql`, and execute the entire script. It creates CampusEventsPhase2, four tables, the view and sample rows. Run once on a fresh database for the demo. It does not drop existing tables or overwrite existing records.
3. If using a different SQL Server instance, set the actual connection string (see below). Make sure the account can read/write the database and that the setup script was executed on that same instance.
4. Open `CampusEvents_Phase2.sln` in Visual Studio with .NET 10 support, or open a terminal in the folder containing the `.csproj` and run:

   ```sh
   dotnet restore
   dotnet build
   dotnet run --launch-profile http
   ```

5. Open `http://localhost:5050` if your terminal does not launch the browser. The HTTP profile is for local testing only. For HTTPS use `dotnet dev-certs https --trust` and `dotnet run --launch-profile https`.

## Connection strings
Default: Windows LocalDB with integrated authentication. For SQL Server Express change Server to `localhost\SQLEXPRESS` if applicable. For a remote SQL Server, use the real host/port and credentials from the administrator. Keep passwords out of GitHub. For example, set an environment variable (replace placeholders, do not literally use them):

PowerShell:
```powershell
$env:ConnectionStrings__CampusEvents = 'Server=HOST,1433;Database=CampusEventsPhase2;User ID=LOGIN;Password=PASSWORD;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5'
```
macOS terminal:
```sh
export ConnectionStrings__CampusEvents='Server=HOST,1433;Database=CampusEventsPhase2;User ID=LOGIN;Password=PASSWORD;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5'
```
`TrustServerCertificate=True` is for an isolated development server; a deployed system should validate the server certificate. LocalDB is Windows-only. On a Mac, install the .NET 10 SDK independently of Visual Studio if your OS supports it, then connect to a reachable SQL Server on a Windows/Linux machine; otherwise use a Windows lab computer. No database server is bundled in this ZIP.

## Demo accounts (fictional local sample data only)
All four accounts use `CampusDemo123!`. Username `organizer` can add/edit/delete events and view attendees. `student`, `student2`, `student3` can register and cancel their own registrations. `student` is already registered for SQU Eats. Two students are registered for CS Workshop, which has three places. The create-account form creates new student accounts with a six-digit ID. Do not use real passwords or expose the demo accounts on a public server.

## What is implemented
- Query strings: event ID in Register, EditEvent and Attendees; login forwards an event ID after sign-in.
- TempData: messages after redirect (login, CRUD and registration).
- Session: username, role and student ID; logout clears it.
- Cookies: Remember filter saves event category for 30 days.
- Application state: singleton ApplicationState shares a thread-safe event-page visit counter across users; resets on restart.
- Cache state: IMemoryCache stores total event count for two minutes, invalidated when events are added/deleted. Event listings and availability are read live from SQL.
- SQL: Students, Events, Registrations, Users; constraints, unique registration, view EventSummary, sample rows, identity keys.
- Direct access: Database.cs uses SqlConnection, SqlCommand and DataTable; transaction commands on Register, EditEvent and CreateAccount. SQL is parameterized. No Phase 1 domain classes or static business-data collections remain.
- INSERT: events, accounts and registrations; UPDATE: editing events; DELETE: events and registrations. Event deletion cascades to registrations. Capacity/duplicate checks and password hash verification happen server-side.

## Run-through before submitting (not yet executed in the preparation environment)
1. Check that the five sample events appear; search and filter. Remember a category, refresh and confirm it persists. Open another browser/private window to see the shared visit count but a different session/cookie. Set filter back to All.
2. Log in as organizer; add a future event, edit its title/venue, verify the list changes and the cached count refreshes; show attendees and checkbox. Delete the new event. Try a capacity of 0 or a past date and confirm validation.
3. Log out and log in as student. Open SQU Eats and confirm duplicate registration is rejected. Register for CS Workshop (the last spot). Refresh the events list; places left should be 0. Log in as student2 or create a fresh student account and confirm full-event registration is disabled; server also rejects it. Log back in as student and cancel CS Workshop through My Registrations. Verify a place is available again.
4. Create a test student account with an unused six-digit ID and email (e.g. 100004, Demo Student, demo4@example.com, 90000005, demo4). Try an invalid ID first; then log in and register for a future event. Check unauthorized direct access to AddEvent while logged in as a student.
5. Restart the app: records persist, the application visit counter resets, and the preference cookie remains. In SSMS run `SELECT * FROM dbo.EventSummary;` and show the four tables and sample data.

## Submission
Upload this project source (including Setup.sql) and your actual recorded video to Moodle and GitHub. Mohammed Al Abdawani withdrew from the course; Abdulaziz is the remaining team member and recorded the demonstration individually. See the contribution document for responsibilities and assistance received. The rubric explicitly disallows MVC and lists 95 itemized marks despite its 100-point heading. No mandatory report or naming convention is specified in the Phase 2 rubric.

Verification: the .NET 8 compatibility copy compiled and ran on a Mac with SQL Server in Docker; login was verified and the demonstration recorded. The submitted .NET 10 target has not been separately compiled or run. Static review and archive/dependency/seed checks were performed.
