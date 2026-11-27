# Dental Care Management System

A simple dental clinic management web application built with **ASP.NET Core MVC, C#, Entity Framework Core, and SQLite**. The system helps a clinic manage patient records, dentist information, appointments, and treatment records through a responsive web interface.

> **Project purpose:** This application was developed as a Visual Programming course project. It is intended as an educational clinic-management system and demonstration project.

---

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Requirements](#requirements)
- [Import and Run the Project in Visual Studio](#import-and-run-the-project-in-visual-studio)
  - [Option A: Import from a ZIP file](#option-a-import-from-a-zip-file)
  - [Option B: Clone from GitHub](#option-b-clone-from-github)
  - [Open the solution in Visual Studio](#open-the-solution-in-visual-studio)
  - [Restore dependencies and build](#restore-dependencies-and-build)
- [Database Setup](#database-setup)
  - [When the SQLite database file is included](#when-the-sqlite-database-file-is-included)
  - [When the SQLite database file is missing](#when-the-sqlite-database-file-is-missing)
- [Run the Application](#run-the-application)
- [How to Use the Application](#how-to-use-the-application)
- [Validation and Business Rules](#validation-and-business-rules)
- [Troubleshooting](#troubleshooting)
- [Important Notes Before Sharing](#important-notes-before-sharing)

---

## Features

### 1. Dashboard

- Displays the total number of patients, dentists, appointments, and treatments.
- Calculates the total value of recorded treatment costs.
- Shows appointments scheduled for the current date.
- Displays the five most recent treatment records.
- Provides quick links to commonly used actions.

### 2. Patient Management

- Register new patients.
- View patient records.
- Edit patient information.
- Delete patient records, subject to the application's relationship rules.
- Search patient records.

### 3. Dentist Management

- Add dentist information.
- View and search dentist records.
- Edit dentist information.
- Delete dentist records when they are not referenced by appointments.

### 4. Appointment Management

- Book an appointment by selecting an existing patient and dentist.
- Set the appointment date and time and enter a reason for the visit.
- View and search appointment records.
- Edit appointment information.
- Change appointment status to **Scheduled**, **Completed**, or **Cancelled**.
- Prevent a dentist from receiving another scheduled appointment at the same exact date and time.
- Reject appointment dates and times in the past.

### 5. Treatment Management

- Add a treatment record for an existing patient.
- Record the treatment name, description, cost, and date.
- View and search treatment records by patient or treatment name.
- Edit treatment information.
- Delete treatment records after confirmation.
- Allow today's date and future dates, while rejecting previous dates.

### 6. Responsive User Interface

- Shared navigation for all main modules.
- Responsive layout for desktop, tablet, and mobile screens.
- Consistent cards, forms, buttons, tables, and alerts.
- Bootstrap-based components and custom CSS styling.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| ASP.NET Core MVC | Web application framework and MVC architecture |
| Entity Framework Core | Object-relational mapping and database access |
| SQLite | Local relational database |
| Bootstrap | Responsive layout and UI components |
| HTML, CSS, Razor | Web pages and presentation |
| JavaScript | Client-side functionality and Bootstrap interactions |
| Visual Studio | Development environment |

**Note:** The exact .NET target version is defined in `DentalCareManagementSystem.csproj`. Install the .NET SDK that matches the `TargetFramework` value in that file. Do not assume the version from this README.

---

## Project Structure

The main project files and folders are organized as follows:

```text
DentalCareManagementSystem/
│
├── Controllers/
│   ├── HomeController.cs
│   ├── PatientsController.cs
│   ├── DentistsController.cs
│   ├── AppointmentsController.cs
│   └── TreatmentsController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Models/
│   ├── Patient.cs
│   ├── Dentist.cs
│   ├── Appointment.cs
│   └── Treatment.cs
│
├── Migrations/
│   └── Entity Framework Core migration files
│
├── Views/
│   ├── Home/
│   ├── Patients/
│   ├── Dentists/
│   ├── Appointments/
│   ├── Treatments/
│   └── Shared/
│       └── _Layout.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
├── DentalCareManagementSystem.csproj
├── DentalCareManagementSystem.sln
└── dentalcare.db                 (SQLite database, when included)
```

The exact contents can vary slightly depending on the version of the project being shared. The `.sln` file is the Visual Studio solution file; the `.csproj` file is the project file.

---

## Requirements

Install these items on the computer where the project will be opened:

1. **Windows 10 or Windows 11** (recommended for the Visual Studio setup described below).
2. **Visual Studio 2022 or a compatible newer Visual Studio version** with the **ASP.NET and web development** workload installed.
3. The **.NET SDK version required by the project**. Check the `<TargetFramework>` element in `DentalCareManagementSystem.csproj` to identify it. For example, `net8.0` requires the .NET 8 SDK.
4. An internet connection for the initial NuGet package restore, unless all required packages are already available locally.

SQLite is included as a NuGet-based database provider. A separate SQLite server installation is not normally required for this project.

### Check the required .NET version

Open `DentalCareManagementSystem.csproj` in a text editor or Visual Studio and find a line similar to:

```xml
<TargetFramework>netX.0</TargetFramework>
```

Replace `netX.0` conceptually with the actual value shown in your project. Install that matching .NET SDK from the official .NET download page:

https://dotnet.microsoft.com/download

If Visual Studio reports that the target framework is unsupported, update Visual Studio or install a Visual Studio version that supports the project's target framework.

---

## Import and Run the Project in Visual Studio

There are two common ways to transfer the project to another computer: using a ZIP file or using GitHub.

### Option A: Import from a ZIP file

Use this option when the project has been shared through Google Drive, email, a USB drive, or another file-sharing service.

1. Download `DentalCareManagementSystem.zip` to the computer.
2. Right-click the ZIP file and select **Extract All**. Do not try to run the project directly from inside the ZIP file.
3. Choose a location that is easy to find, such as:

   ```text
   C:\Projects\DentalCareManagementSystem\
   ```

4. Open the extracted folder.
5. Find `DentalCareManagementSystem.sln`.
6. Double-click the `.sln` file. Alternatively, open Visual Studio and select **Open a project or solution**, then select the `.sln` file.
7. Wait for Visual Studio to load the solution and restore its NuGet packages.

If the ZIP does not contain a `.sln` file, open `DentalCareManagementSystem.csproj` through **File → Open → Project/Solution** instead.

### Option B: Clone from GitHub

Use this option if the source code is available in a GitHub repository.

1. Install Git for Windows if it is not already installed: https://git-scm.com/downloads
2. Open Visual Studio.
3. Select **Clone a repository** from the start window. You can also use **Git → Clone Repository** from the menu.
4. Paste the repository URL, for example:

   ```text
   https://github.com/YOUR_USERNAME/dental-care-management-system.git
   ```

5. Choose a local folder where the repository should be downloaded.
6. Click **Clone**.
7. When Visual Studio opens the repository, open `DentalCareManagementSystem.sln` if it does not open automatically.

Replace the example URL with the actual repository URL. The repository must be accessible to the person cloning it.

### Open the solution in Visual Studio

After opening the solution:

1. In **Solution Explorer**, confirm that the `DentalCareManagementSystem` project is loaded.
2. If the project is shown as unavailable or Visual Studio asks for a framework, check that the required .NET SDK is installed.
3. Right-click the `DentalCareManagementSystem` project and select **Set as Startup Project** if it is not already the startup project.
4. Keep the solution structure intact. Do not move individual controller, model, view, or migration folders outside the project.

### Restore dependencies and build

Visual Studio usually restores NuGet packages automatically after opening the project.

To restore them manually:

1. Right-click the solution in **Solution Explorer**.
2. Select **Restore NuGet Packages** if that option is available.
3. Wait for the restore operation to finish.
4. Select **Build → Build Solution** from the Visual Studio menu, or press `Ctrl + Shift + B`.
5. Check the **Error List** window. Resolve any missing SDK or package errors before running the application.

You can also restore and build from a terminal opened in the folder containing the `.csproj` file:

```bash
dotnet restore
dotnet build
```

---

## Database Setup

This project uses **SQLite**. The database is a local file rather than a separately hosted database server.

The project may be shared with the `dentalcare.db` file. If that file is not included, the database can normally be created from the existing Entity Framework Core migrations.

### When the SQLite database file is included

1. Confirm that `dentalcare.db` is present in the project folder or in the location expected by the connection string.
2. Open `appsettings.json` and inspect the database connection string.
3. Open `Program.cs` and confirm that the `ApplicationDbContext` is configured to use SQLite.
4. Keep the database file in the path expected by the application. Do not rename or move it unless you also update the connection string or database path configuration.
5. Run the application. The existing database records should be available if the application points to that same database file.

The exact connection string can differ between project versions. A common SQLite connection string looks like this:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=dentalcare.db"
}
```

This is an example only. Keep the actual connection-string key and value already used by your project's `Program.cs` and `appsettings.json`.

### When the SQLite database file is missing

If `dentalcare.db` was not included, create or update the database using the migrations already included in the project.

**Using Visual Studio Package Manager Console:**

1. Open **Tools → NuGet Package Manager → Package Manager Console**.
2. In the **Default project** dropdown, select the project that contains `ApplicationDbContext` and the `Migrations` folder (normally `DentalCareManagementSystem`).
3. Make sure `DentalCareManagementSystem` is also selected as the startup project in Solution Explorer.
4. Run:

   ```powershell
   Update-Database
   ```

5. Wait for the command to complete. Entity Framework Core should apply the existing migrations and create/update the SQLite database.
6. Run the application and check that the pages load.

**Using the .NET CLI instead:**

Open a terminal in the project directory and run:

```bash
dotnet ef database update
```

The CLI command requires the Entity Framework Core CLI tool and the project's EF Core design-time package to be available. If the command is not recognized, use the Visual Studio Package Manager Console or install/configure the EF Core CLI tool for the project's EF Core version.

**Important:** The project already contains a `Migrations` folder. Do not create another initial migration just because the database file is missing. Use `Update-Database` to apply the existing migrations. Only create a new migration when the model has intentionally changed and you understand the database change required.

If `Update-Database` reports that no migrations are available or that the context cannot be found, check the selected Default project, startup project, `ApplicationDbContext` configuration, and EF Core package versions.

---

## Run the Application

1. Open the solution in Visual Studio.
2. Confirm that `DentalCareManagementSystem` is the startup project.
3. Select the HTTPS launch profile from the run dropdown if one is available.
4. Press `F5` to run with debugging, or `Ctrl + F5` to run without debugging.
5. Visual Studio should open the application in a browser.

The local address may look similar to:

```text
https://localhost:7268/
```

The port can be different on another computer. Use the URL opened by Visual Studio rather than assuming that the port will always be `7268`.

### HTTPS development certificate

On a new computer, the browser may show a development-certificate warning or the HTTPS profile may fail because the local ASP.NET Core development certificate is not trusted.

On Windows, open a terminal and run:

```bash
dotnet dev-certs https --trust
```

Approve the Windows confirmation prompt if one appears, then restart the application. This certificate is for local development; it is not a production website certificate.

---

## How to Use the Application

After the website opens, use the navigation bar to access the modules.

### Recommended first-time workflow

1. **Patients:** Register one or more patients.
2. **Dentists:** Add the dentist records available at the clinic.
3. **Appointments:** Book an appointment by selecting a patient and dentist. Enter the appointment date, time, and reason.
4. **Treatments:** Add a treatment for an existing patient. Enter the treatment name, description, cost, and date.
5. **Dashboard:** Return to the Dashboard to see the updated counts, treatment-cost total, today's appointments, and recent treatments.

Some modules require existing records. For example, an appointment needs an existing patient and dentist, and a treatment needs an existing patient.

---

## Validation and Business Rules

- Required fields are validated before records are saved.
- Appointment dates and times in the past are rejected.
- Today's date is allowed for treatment records; earlier dates are rejected.
- A dentist cannot have two **Scheduled** appointments at the same exact date and time according to the current availability check.
- Appointment status can be set to `Scheduled`, `Completed`, or `Cancelled`.
- Treatment cost must be between 0 and 1,000,000 according to the model's range validation.
- Patient and dentist dropdowns use existing database records.

**Appointment availability note:** The current check compares the exact appointment date and time. It does not calculate appointment-duration overlaps. For example, it does not yet treat a 10:00 appointment and a 10:30 appointment as conflicting based on a fixed appointment duration.

**Dashboard revenue note:** The displayed total is the sum of treatment costs recorded in the system. It is not a payment ledger and should not be interpreted as verified money collected by the clinic.

---

## Troubleshooting

### 1. Visual Studio says the .NET SDK or target framework is missing

- Open `DentalCareManagementSystem.csproj`.
- Check the `<TargetFramework>` value.
- Install the matching .NET SDK.
- Update Visual Studio if the installed version does not support that target framework.
- Close and reopen Visual Studio, then rebuild the solution.

### 2. NuGet packages do not restore

- Check the internet connection.
- Right-click the solution and select **Restore NuGet Packages**.
- Open **View → Output** and select the NuGet output source to inspect restore errors.
- Confirm that package versions are compatible with the project's target framework.

### 3. The application builds but fails when opening a page

- Check the Visual Studio **Output** window and the browser error page.
- Confirm that the SQLite database file exists at the configured path.
- Confirm that the connection string in `appsettings.json` matches the configuration used in `Program.cs`.
- If the database file is missing, apply the existing migrations using `Update-Database`.

### 4. The application opens, but existing records are missing

- Confirm that the correct `dentalcare.db` file was copied.
- Check the database file path. SQLite can create a new, empty database if the application points to a different file path.
- Check the connection string and any database-path logic in `Program.cs`.

### 5. `Update-Database` cannot find the DbContext or migrations

- Set `DentalCareManagementSystem` as the startup project.
- Select the project containing `ApplicationDbContext` as the Package Manager Console Default project.
- Confirm that the `Migrations` folder is included in the project.
- Confirm that the EF Core tools, design package, and provider packages are compatible with the project's EF Core version.

### 6. The browser reports an HTTPS certificate problem

Run:

```bash
dotnet dev-certs https --trust
```

Restart the application and browser. If necessary, use the HTTP launch profile for local testing if the project provides one.

### 7. A port or localhost address is different

This is normal. Visual Studio may assign a different local port on another computer. Open the URL launched by Visual Studio.

---

## Important Notes Before Sharing

- Share the complete solution folder, including the `.sln`, `.csproj`, `Controllers`, `Models`, `Views`, `Data`, `Migrations`, `wwwroot`, `Program.cs`, and `appsettings.json` files.
- Include `dentalcare.db` when the recipient needs to see the same demonstration records. Verify that the connection string points to the included file.
- Do not include `bin`, `obj`, or `.vs` in a ZIP archive; Visual Studio can recreate these generated folders during restore and build.
- Do not remove the `Migrations` folder. It is needed to create or update the database when the SQLite file is not provided.
- Do not share real patient data, passwords, API keys, or other confidential information. Use fictional demonstration data when sharing the project publicly or submitting it for evaluation.
- This README describes how to run the application locally in Visual Studio. It does not describe deployment to a public hosting provider.

---

## Author / Project Information

**Project:** Dental Care Management System  
**Project type:** ASP.NET Core MVC web application  
**Database:** SQLite  
**Development environment:** Visual Studio  
**Purpose:** Visual Programming course project

---

## License

No license has been specified for this project. If the source code will be published publicly on GitHub, add a license file only after deciding how others may use, modify, and distribute the code.
