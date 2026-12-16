BY Sridhar/AI&DS
# Module 9: Logging
## Audit & Error Logging for Student API

### Project Overview
This project demonstrates structured logging in an ASP.NET Core Web API using Serilog.

The application records student lookup activities, missing student warnings, and unexpected exceptions.

### Technologies Used
- C#
- ASP.NET Core Web API (.NET 10)
- Serilog
- SQL Server not required
- Postman

### NuGet Packages
- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File

### Logging Levels

**Information:** Records successful student lookups.

**Warning:** Records student IDs that do not exist.

**Error:** Records unexpected exceptions with exception details.

### Log Storage
Logs are displayed in the application console and saved in daily rolling text files.

Log file location:
`logs/student-api-.txt`

### Testing
API endpoints were tested using Postman.

- GET all students – 200 OK
- GET student by ID – 200 OK
- GET missing student – 404 Not Found
- Test error endpoint – 500 Internal Server Error

### Conclusion
Successfully implemented structured logging using Serilog in an ASP.NET Core Web API,
with console logging and persistent daily rolling file logging.
