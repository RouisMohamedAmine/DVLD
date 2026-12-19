<div align="center">

<img src="docs/assets/banner.svg" alt="DVLD – Driving & Vehicle License Department" width="100%">

<br>

**A Windows Forms desktop application for managing the core operations of a Driving & Vehicle License Department.**

<br>

<img src="https://img.shields.io/badge/C%23-000000?style=for-the-badge&logo=csharp&logoColor=white" alt="C#">
<img src="https://img.shields.io/badge/.NET_Framework-4.7.2-3A3A3A?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Framework 4.7.2">
<img src="https://img.shields.io/badge/Windows_Forms-000000?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms">
<img src="https://img.shields.io/badge/SQL_Server-3A3A3A?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="Microsoft SQL Server">
<img src="https://img.shields.io/badge/ADO.NET-000000?style=for-the-badge&logoColor=white" alt="ADO.NET">
<img src="https://img.shields.io/badge/Architecture-Three--Tier-FFFFFF?style=for-the-badge&labelColor=000000" alt="Three-Tier Architecture">

<br><br>

[Overview](#overview) &nbsp;•&nbsp;
[Features](#key-features) &nbsp;•&nbsp;
[Screenshots](#application-screenshots) &nbsp;•&nbsp;
[Architecture](#architecture) &nbsp;•&nbsp;
[Getting Started](#getting-started)

</div>

<img src="docs/assets/divider.svg" alt="" width="100%">

## Table of Contents

1. [Overview](#overview)
2. [Key Features](#key-features)
3. [Application Screenshots](#application-screenshots)
4. [Architecture](#architecture)
5. [Technologies Used](#technologies-used)
6. [Database](#database)
7. [Getting Started](#getting-started)
8. [People Images Directory](#people-images-directory)
9. [Project Structure](#project-structure)
10. [Author](#author)

<img src="docs/assets/divider.svg" alt="" width="100%">

## Overview

**DVLD** simulates the core administrative operations of a driving license department. It provides a centralized Windows desktop system for handling personal records, system users, drivers, license applications, tests, and the different types of driving licenses.

The solution is built on a **three-tier architecture** that separates the presentation, business logic, and data access layers, keeping the codebase organized, maintainable, and easy to extend.

| | |
|---|---|
| **Type** | Windows Forms desktop application |
| **Language** | C# |
| **Framework** | .NET Framework 4.7.2 |
| **Database** | Microsoft SQL Server (`DVLD_Demo`) |
| **Data access** | ADO.NET |
| **Architecture** | Three-tier (Presentation · Business · Data Access) |

<img src="docs/assets/divider.svg" alt="" width="100%">

## Key Features

<table>
  <tr>
    <td width="33%" valign="top">
      <h4>People Management</h4>
      Manage personal information and records, with filtering and the ability to add new people.
    </td>
    <td width="33%" valign="top">
      <h4>User Management</h4>
      Manage system users and their information, including account active status.
    </td>
    <td width="33%" valign="top">
      <h4>Driver Management</h4>
      Handle driver records and see the number of active licenses per driver.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h4>License Applications</h4>
      Manage driving license applications and application types.
    </td>
    <td valign="top">
      <h4>Tests Management</h4>
      Handle the tests associated with license procedures, including test types and test retakes.
    </td>
    <td valign="top">
      <h4>Driving Licenses</h4>
      Manage different license types and their related records.
    </td>
  </tr>
</table>

### License services available from the Applications menu

- **New Driving License** — local and international
- **Renew Driving License**
- **Replacement for Lost or Damaged License**
- **Release Detained Driving License**
- **Retake Test**
- **Manage Applications**, **Detain Licenses**, **Manage Application Types**, and **Manage Test Types**

<img src="docs/assets/divider.svg" alt="" width="100%">

## Application Screenshots

> [!NOTE]
> All data shown below is demo data from the sample database.

### Sign-in and Navigation

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/01-login.jpg" alt="DVLD login screen" width="100%">
      <br>
      <b>Login</b><br>
      <sub>Username and password sign-in with a show/hide password toggle and a "Remember Me" option.</sub>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/02-main-window.jpg" alt="DVLD main window" width="100%">
      <br>
      <b>Main Window</b><br>
      <sub>Top navigation bar giving access to Applications, People, Users, Drivers, and Account Settings.</sub>
    </td>
  </tr>
</table>

<div align="center">
  <img src="docs/screenshots/03-applications-menu.jpg" alt="Applications menu with Driving License Services expanded" width="85%">
  <br>
  <b>Applications Menu</b><br>
  <sub>Driving License Services (new local/international license, renewal, replacement, release of detained license, retake test), plus application, detention, and test management.</sub>
</div>

### Records Management

<div align="center">
  <img src="docs/screenshots/04-manage-people.jpg" alt="Manage People screen" width="90%">
  <br>
  <b>Manage People</b><br>
  <sub>Browse and filter personal records (ID, national number, names, gender, date of birth, nationality, phone, email) and add new people.</sub>
</div>

<br>

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/05-manage-users.jpg" alt="Manage Users screen" width="100%">
      <br>
      <b>Manage Users</b><br>
      <sub>System accounts linked to people records, with username and active status.</sub>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/06-manage-drivers.jpg" alt="Manage Drivers screen" width="100%">
      <br>
      <b>Manage Drivers</b><br>
      <sub>Driver records with national number, full name, creation date, and active license count.</sub>
    </td>
  </tr>
</table>

<img src="docs/assets/divider.svg" alt="" width="100%">

## Architecture

The project follows a **Three-Tier Architecture** to separate responsibilities and improve maintainability.

| Layer | Project | Responsibility |
|---|---|---|
| **Presentation** | `DVLDInterfaceLayer` | Windows Forms interface and user interaction |
| **Business Logic** | `DVLD-BuisnessLayer` | Business rules and application logic |
| **Data Access** | `DVLD-DataAccessLayer` | Database operations and data retrieval |

```mermaid
flowchart LR
    A["Presentation Layer<br/><b>DVLDInterfaceLayer</b><br/>Windows Forms"]
    B["Business Logic Layer<br/><b>DVLD-BuisnessLayer</b><br/>Rules and logic"]
    C["Data Access Layer<br/><b>DVLD-DataAccessLayer</b><br/>ADO.NET"]
    D[("Microsoft SQL Server<br/><b>DVLD_Demo</b>")]
    A --> B --> C --> D
```

This separation keeps the application organized and makes the code easier to maintain and extend.

<img src="docs/assets/divider.svg" alt="" width="100%">

## Technologies Used

| Category | Technology |
|---|---|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| User Interface | Windows Forms |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET |
| Architecture | Three-Tier Architecture |
| IDE | Visual Studio |

<img src="docs/assets/divider.svg" alt="" width="100%">

## Database

The application uses **Microsoft SQL Server** as its database management system.

A database script is included in the repository:

```text
DVLD_DB/DVLD.sql
```

Run this script in **SQL Server Management Studio (SSMS)** to create and populate the demo database **before** launching the application.

<img src="docs/assets/divider.svg" alt="" width="100%">

## Getting Started

### Prerequisites

- Visual Studio
- .NET Framework 4.7.2
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Installation and Configuration

**1. Clone the repository**

```bash
git clone https://github.com/RouisMohamedAmine/DVLD.git
```

**2. Open the solution**

Open `DVLD.sln` in Visual Studio.

**3. Create the database**

Open `DVLD_DB/DVLD.sql` in SQL Server Management Studio and execute it.

**4. Configure the connection string**

Open the application's `App.config` file and update the connection string to match your SQL Server instance:

```xml
<connectionStrings>
  <add name="myDbConnection"
       connectionString="Server=YOUR_SERVER_NAME;Database=DVLD_Demo;Integrated Security=True" />
</connectionStrings>
```

> [!TIP]
> Replace `YOUR_SERVER_NAME` with the server name shown when you connect in SSMS. `Integrated Security=True` uses Windows Authentication.

**5. Build and run**

Build the solution in Visual Studio and run the application.

<img src="docs/assets/divider.svg" alt="" width="100%">

## People Images Directory

The project uses a `DVLD-PeopleImages` directory to store images associated with people records.

> [!IMPORTANT]
> Keep the `DVLD-PeopleImages` directory alongside the solution files so the application can access the image files.

<img src="docs/assets/divider.svg" alt="" width="100%">

## Project Structure

```text
DVLD/
│
├── DVLDInterfaceLayer/        # Windows Forms UI
├── DVLD-BuisnessLayer/        # Business logic
├── DVLD-DataAccessLayer/      # Data access
├── DVLD_DB/
│   └── DVLD.sql               # Database script
├── DVLD-PeopleImages/         # People images
├── docs/
│   ├── assets/                # README banner and divider
│   └── screenshots/           # Application screenshots
└── DVLD.sln
```

The structure above is a high-level overview. Refer to the repository for the complete project structure.

<img src="docs/assets/divider.svg" alt="" width="100%">

## Author

**Mohamed Amine Rouis**

[![GitHub](https://img.shields.io/badge/GitHub-@RouisMohamedAmine-000000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/RouisMohamedAmine)

<br>

<div align="center">
  <sub><b>DVLD</b> — a C# desktop application focused on database management, layered architecture, and real-world administrative workflows.</sub>
</div>
