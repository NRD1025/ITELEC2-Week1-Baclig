# ITELEC2 Week 1 Activity

Name: Bernard Angelo Baclig
Section: 3.5BSIT

## Programs
- Program1_Hello: Prints a greeting, my name, section, and the application I would like to build.
- Program2_Profile: Stores a student profile using variables and displays the information.
- Program3_BillSplitter: Demonstrates integer division, remainder, and exact division using a bill-splitting scenario.

## What I Learned
- Compile errors I triggered:
  - CS1002: This error means a semicolon (;) is missing at the end of a statement.
  - CS0103: This error means a name or identifier does not exist in the current context, often caused by misspelling or incorrect capitalization.

- My prediction for 250 / 4 with int values was 62.5, and the result was 62 because when two int values are divided in C#, the decimal portion is removed. To get the exact result of 62.5, one of the values must be converted to a double.

## Student Records System

The `StudentRecordsSystem` folder contains the Week 4 capstone prototype, extended for Week 6 with a login form, salted PBKDF2 password hashes, student record management, CSV export, a saved course setting, version display, and application logging. It is a Windows Forms application targeting .NET 10 and uses SQL Server LocalDB by default.

### Prerequisites

- Windows with the .NET 10 SDK and Windows Forms desktop components (Visual Studio's .NET desktop development workload is recommended).
- SQL Server LocalDB. SQL Server Management Studio is optional but provides a graphical way to run the database script.
- Excel or another spreadsheet program to inspect exported CSV reports.

### Database setup

1. Open `StudentRecordsSystem/Database.sql` in SQL Server Management Studio and execute it against `(localdb)\MSSQLLocalDB`.
2. Confirm that the `StudentAttendanceDb` database contains `dbo.Students` and `dbo.Users`.
3. The application uses the LocalDB connection by default. To use a different SQL Server, set the `STUDENT_ATTENDANCE_CONNECTION_STRING` environment variable before launching the application. Do not commit credentials or secrets to the repository.

### Build and run

From the repository root, run:

```powershell
dotnet build .\StudentRecordsSystem\StudentRecordsSystem.csproj
dotnet run --project .\StudentRecordsSystem\StudentRecordsSystem.csproj
```

On first launch, use **Create account** on the login form, then sign in. The account's password is stored as a PBKDF2 hash with a random salt; the plaintext password is not saved. Closing the login form without signing in exits the application.

### Main workflows

- Add a student by entering a name, choosing a course, and entering a year level from 1 through 4.
- Select a listed student to edit the fields, then choose **Update Student** or **Delete Selected**. Deletion asks for confirmation.
- Choose **Export CSV Report** to save the student list as CSV. Text columns are quoted and escaped so commas and quotes in names do not shift columns.
- The last selected course is stored in `%AppData%\StudentRecordsSystem\settings.txt`.
- The main form displays the product version. Failed logins and failed saves are logged to `%AppData%\StudentRecordsSystem\app.log`; passwords are not logged.

### Verification checklist

Record the actual outcome and evidence for each check; do not mark a check as passed until it has been run.

- Sign in with a valid account; verify an invalid username and password are both rejected with the same message.
- Add, update, and delete fictional student records; verify the list reflects each change in the database.
- Select a course, close and reopen the app, and verify the setting is restored.
- Export a student whose name contains a comma and open the CSV to confirm the name remains in one column.
- Cause a failed login and failed save; verify the log contains time, level, version, and username where applicable, but no password.
- Install through ClickOnce and record the install/update behavior. The tested local-folder setup required rerunning `setup.exe`; automatic update checking needs a supported URL or UNC location before relying on it.

### Architecture and limitations

`Program.cs` shows `LoginForm` modally and starts `MainForm` only after successful authentication. Forms call `StudentRepository`, which performs parameterized SQL operations against `StudentAttendanceDb`. `PasswordHasher` creates and verifies password hashes, and `AppLogger` writes log entries under the user's AppData directory.

The current default database is LocalDB on the user's computer, so other computers or Windows accounts need their own database setup and connection configuration. This is a desktop Windows application; the app currently has no student search feature. ClickOnce automatic updates have not been verified from a shared URL or UNC update location.
