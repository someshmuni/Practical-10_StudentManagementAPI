PRACTICAL 10 - STUDENT MANAGEMENT REST API
==========================================

Visual Studio 2022 project | ASP.NET Core Web API | .NET 8 | SQL Server LocalDB

WHAT THIS PROJECT CONTAINS
--------------------------
- GET    /api/students       : Get all students
- GET    /api/students/{id}  : Get one student
- POST   /api/students       : Add a student
- PUT    /api/students/{id}  : Update a student
- DELETE /api/students/{id}  : Delete a student
- Swagger UI for testing the API
- RequestLoggingMiddleware
- ExceptionHandlingMiddleware
- Student model with validation
- SQL Server LocalDB database setup script

OPEN IN VISUAL STUDIO 2022
--------------------------
1. Extract the ZIP to a normal folder (do not open the ZIP directly).
2. Open Visual Studio Installer and make sure the workload
   "ASP.NET and web development" is installed.
3. Make sure the .NET 8 SDK is installed.
4. In Visual Studio 2022 choose File > Open > Project/Solution.
5. Select StudentManagementAPI.sln from the extracted folder.
6. Wait for NuGet package restore to finish.
7. In Visual Studio, open Tools > SQL Server > New Query, or open
   SQL Server Object Explorer and connect to:
       (localdb)\\MSSQLLocalDB
8. Open Database_Setup.sql and execute it. The script creates the
   StudentAPI database, Students table and two sample rows.
9. In Solution Explorer, right-click StudentManagementAPI and choose
   Set as Startup Project (if it is not already bold).
10. Press F5 or Ctrl+F5.
11. Swagger should open. If it does not, browse to:
       https://localhost:7081/swagger
    or use the exact HTTPS URL shown in the Visual Studio Output/browser.

TEST IN SWAGGER
---------------
GET all:
  GET /api/students

GET one:
  GET /api/students/1

POST body:
{
  "name": "Somesh",
  "email": "somesh@gmail.com",
  "course": "CSE"
}

PUT /api/students/1 body:
{
  "name": "Somesh Updated",
  "email": "somesh@gmail.com",
  "course": "CSE"
}

DELETE:
  DELETE /api/students/1

DATABASE CONNECTION
-------------------
appsettings.json uses:
Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentAPI;Integrated Security=True;TrustServerCertificate=True

If your LocalDB instance is unavailable:
- Open Visual Studio Installer > Individual components and install SQL Server
  Express LocalDB.
- In SQL Server Object Explorer connect to (localdb)\\MSSQLLocalDB.
- Execute Database_Setup.sql again.

COMMON VISUAL STUDIO ISSUES
---------------------------
- "The SDK ... specified could not be found":
  Install .NET 8 SDK and restart Visual Studio.
- "Project type is not supported":
  Install the "ASP.NET and web development" workload.
- NuGet restore errors:
  Right-click the solution > Restore NuGet Packages, then Build > Rebuild.
- SQL network/instance error:
  Confirm LocalDB is installed and that the server name is exactly
  (localdb)\\MSSQLLocalDB.
- Database does not exist:
  Execute Database_Setup.sql before running the API.

NOTES ABOUT THE SUPPLIED PDF
----------------------------
The practical PDF targets net8.0 and demonstrates Swagger, SQL Server,
CRUD controller actions and two custom middleware classes. This project
implements those same features in a complete Visual Studio solution.
The PDF's sample shows GET/POST/PUT/DELETE endpoints and Swagger results
on pages 7-11.
