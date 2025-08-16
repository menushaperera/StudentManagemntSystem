# Skills International — Student Registration System

A C# WinForms + SQL Server project for managing student registrations at **Skills International**. It implements secure login and full CRUD for student records, aligned with the original assignment brief.

> **Default credentials (for demo/dev):**  
> Username: `Admin` • Password: `Skills@123`

## Features
- **Login & Logout**
  - Authenticates a single admin user (extensible to multiple users).
  - Shows clear error messages for invalid credentials.
  - Logout returns to the Login form.
- **Student Registration (CRUD)**
  - Create, Search (by Reg No), Update, and Delete student records.
  - Form sections: Student Registration, Basic Details, Contact Details, Parent Details.
  - Input helpers: Date picker for DOB, gender radio buttons, and Reg No dropdown.
- **Quality-of-life**
  - Clear buttons on both forms.
  - Confirmation prompts on Exit and Delete.
  - Basic input validation and error reporting.

## Tech Stack
- **Language/UI:** C# (.NET Framework) WinForms
- **Database:** Microsoft SQL Server (LocalDB or full SQL Server)
- **IDE:** Visual Studio

## Screens & Flow (from the report)
- **Login form** → **Registration form** on success; shows error toast on failure (see report pages 7–8).
- **Registration form** with CRUD actions and logout (see report pages 5–10).
- **Database** tables for `Registration` and `Logins` (see report page 10).
- **Code snippets** for Login, Register, Search, Update, Clear, Delete, Logout (see report pages 11–14).

> If you want in-repo screenshots, add PNGs to `docs/images/` and reference them below.

## Getting Started

### Prerequisites
- Visual Studio (Community or higher) with **.NET desktop development** workload.
- Microsoft SQL Server or **LocalDB** (installed with VS).
- SQL Server Management Studio (SSMS) recommended.

### 1) Create the database
Open SSMS and run the following script (adjust file paths if you use full SQL Server):

```sql
-- Create database
CREATE DATABASE [Student];
GO
USE [Student];
GO

-- Users table (optional extension for >1 user)
IF OBJECT_ID('dbo.Logins', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Logins (
        [username] NVARCHAR(50) NOT NULL PRIMARY KEY,
        [password] NVARCHAR(255) NOT NULL -- For production, store a salted hash instead
    );

    -- Seed the default demo user
    INSERT INTO dbo.Logins ([username],[password])
    VALUES (N'Admin', N'Skills@123');
END
GO

-- Core registration table
IF OBJECT_ID('dbo.Registration', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Registration (
        [reg_no]       NVARCHAR(20)  NOT NULL PRIMARY KEY,
        [first_name]   NVARCHAR(100) NOT NULL,
        [last_name]    NVARCHAR(100) NOT NULL,
        [dob]          DATE          NOT NULL,
        [gender]       NVARCHAR(10)  NOT NULL CHECK ([gender] IN (N'Male', N'Female')),
        [address]      NVARCHAR(300) NOT NULL,
        [email]        NVARCHAR(150) NULL,
        [mobile_phone] NVARCHAR(30)  NULL,
        [home_phone]   NVARCHAR(30)  NULL,
        [parent_name]  NVARCHAR(150) NULL,
        [nic]          NVARCHAR(20)  NULL,
        [contact_no]   NVARCHAR(30)  NULL
    );
END
GO
```

### 2) Configure the app connection string
In **App.config** (WinForms project), set a connection string. Examples for LocalDB and full SQL Server are below—use one:

```xml
<!-- LocalDB (Visual Studio default) -->
<configuration>
  <connectionStrings>
    <add name="StudentDb"
         connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Student.mdf;Integrated Security=True;Connect Timeout=30;"
         providerName="System.Data.SqlClient" />
  </connectionStrings>
</configuration>
```

```xml
<!-- Full SQL Server -->
<configuration>
  <connectionStrings>
    <add name="StudentDb"
         connectionString="Server=YOUR_SERVER_NAME;Database=Student;Trusted_Connection=True;MultipleActiveResultSets=true;"
         providerName="System.Data.SqlClient" />
  </connectionStrings>
</configuration>
```

Ensure your data access code reads the same name (e.g., `StudentDb`) via `ConfigurationManager.ConnectionStrings`.

### 3) Build & Run
1. Open the solution in Visual Studio.
2. Restore NuGet packages if any are used.
3. Press **F5** to run.  
4. Login with the default credentials (above), then use the Registration form to add/search/update/delete students.

## Usage Notes
- **Search** uses *Registration Number* (Reg No).
- **Delete** removes the record identified by Reg No (with confirmation).
- **Exit** on the Login form prompts *Yes/No* before closing the app.
- **Logout** hides Registration and re-opens the Login form.

## Project Structure (suggested)
```
/SkillsInternational/
  /Data/
    Db.cs                 # Connection helper & commands
  /Models/
    Student.cs            # Data model (optional)
  /Forms/
    LoginForm.cs          # Login, Clear, Exit
    RegistrationForm.cs   # Register, Search, Update, Delete, Clear, Logout
  App.config
  README.md
```
> Actual filenames may differ if you already have an existing project; keep logical separation of concerns.

## Validation & Security (quick tips)
- Validate email/phone formats before saving.
- Wrap DB calls in `using` blocks and parameterize *every* query to avoid SQL injection.
- Consider replacing plaintext passwords with a strong salted hash (e.g., PBKDF2/Argon2) and never store them in code.

## Troubleshooting
- **Cannot connect to DB**: Test the connection string in SSMS; check SQL Server/LocalDB is running.
- **Date format issues**: Ensure `DateTimePicker` value is inserted as `DATE` (parameterized).
- **No records on search**: Verify the Reg No exists; confirm the correct database name is selected in the connection string.

## Acknowledgements
- Based on the assignment brief and screenshots from the original report for the **Assured Diploma in Information Technology** module “Final Project”.

---

If you want, I can integrate this README directly into your solution folder or tailor it to your exact namespaces and filenames.
