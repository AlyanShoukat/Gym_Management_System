GYM MANAGEMENT SYSTEM - DATABASE INTEGRATION

Project type: C# Windows Forms (.NET 10)
SQL Server: DESKTOP-RDBGT37
Database: gym_DB
Authentication: Windows Authentication

IMPORTANT SETUP
1. Open the solution file: Gym_Management_System.slnx
2. Open DbHelper.cs.
3. Check this connection string:
   Server=DESKTOP-RDBGT37;Database=gym_DB;Integrated Security=True;TrustServerCertificate=True;
4. If your SQL Server instance name is different, update the Server value.
5. Make sure the Windows account running the application has permission to access gym_DB.
6. Build the project. Visual Studio will restore the Microsoft.Data.SqlClient NuGet package.
7. Run the project and sign in using one of the three Admin records in the Users table.

IMPLEMENTED
- Login check against Users table.
- Trainer: view, add, edit and delete.
- Member: view, add, edit and delete.
- Class: view, add, view schedule and set a new start time (end time is set one hour later).
- Payment: view and add payment.
- Reports: member, trainer, payment and attendance grids.
- Basic input validation and MessageBox messages.
- SQL commands use parameters and connections are opened/closed with using blocks.

NOTES
- Add Member assigns the currently logged-in Admin User_ID. This supports all three Admin IDs.
- The Add Member screen did not contain a Gender field, so its existing Number field is relabeled Gender and accepts Male or Female.
- The existing project has no separate Attendance entry form. The Attendance table is displayed in the Attendance Report. Existing Attendance records remain unchanged.
- Existing database tables and their columns are expected to match the SQL schema shared in the conversation.
- Passwords are checked as stored in the current Users table. This matches the supplied coursework database schema; it is not a recommended production password-storage design.
