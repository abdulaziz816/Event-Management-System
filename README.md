# Campus Events · COMP4701 Phase 3

Abdulaziz Junaid Mohiddin (145438) · Fall 2026

## Run locally

1. Install the .NET 10 SDK and SQL Server. Connect to LocalDB (MSSQLLocalDB) in SSMS and run the whole Database/Setup_Phase3.sql file, including the first SET statements. It creates CampusEventsPhase3 with four tables and sample records. It does not delete existing data. To use another SQL Server instance, set the ConnectionStrings__CampusEvents environment variable for Campus. Keep credentials out of Git.
2. From the folder with Phase3.sln run `dotnet build Phase3.sln`. NuGet needs internet access on the first run.
3. In one terminal run `dotnet run --project Campus --launch-profile http`. Open http://localhost:5050 for the main site.
4. In another terminal in the same folder run `dotnet run --project Remote --launch-profile http`. Open http://localhost:5051 for the remote student site. Start both sites even if you only want to use the second one.

Use the local demo accounts only. The password is `CampusDemo123!` for `organizer`, `student`, `student2` and `student3`. The remote site accepts students only. The student account starts with SQU Eats and there is one place left in CS Workshop. Event dates are relative to the first run of the script. Add new future events if the sample dates have passed.

## What to try

- Sign in as organizer. Add a workshop, change the venue, search for the title and view attendees. Deleting an event also deletes its registrations after confirmation.
- Sign in as student. Search by title, venue or category. Register for a workshop. Under My registrations change the event, then cancel the registration.
- Repeat through Remote and refresh the main site to see the same data. A student can only manage their own registrations.

## Code

Campus/Models/CampusContext.cs maps Users, Students, Events and Registrations. Search uses LINQ to calculate availability. Campus/Controllers contains the MVC actions and EventsApiController. The two websites have separate sessions. Remote/Models/EventsClient.cs forwards the API session cookie for the signed-in student. Remote has no database connection.

| HTTP method | API path | Form or query fields |
| --- | --- | --- |
| POST | /api/signup | StudentID, FullName, Email, Phone, Username, Password |
| POST | /api/login | Username, Password |
| GET | /api/events | q (optional), mine (true for my registrations) |
| POST | /api/registrations | eventID |
| PUT | /api/registrations/{id} | eventID for the replacement event |
| DELETE | /api/registrations/{id} | registration ID in the path |
| POST | /api/logout | none |

Requests use form fields and responses use JSON. Log in first and keep the session cookie. The id in PUT and DELETE is the registration number. The API checks ownership using the student ID from the session. SQL is only used for database setup. The existing Phase 2 password helper is kept for account compatibility.

This is a local class demonstration using HTTP. Use test data only. The WebClient warning is expected with the lecture 7 example. Both sites must use the ports above. Sign in again if the server restarts or the session expires.
