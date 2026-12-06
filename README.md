<div align="center">

# 📇 Contacts Management System

### A Menu-Driven C# Console Application for Managing Contacts & Countries

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Layer-blue?style=for-the-badge)

</div>

A structured console application built with **C#** and **.NET Framework 4.8**, designed to manage contacts and countries through an interactive, menu-driven interface.

The project follows a **3-Layer Architecture**, separating presentation, business logic, and data access into independent projects. It also features reusable screen components, input validation, and confirmation-based operations.

---

## 📑 Table of Contents

- [Screenshots](#-screenshots)
- [Features](#-features)
- [Architecture](#%EF%B8%8F-architecture)
- [Project Structure](#-project-structure)
- [Technologies Used](#-technologies-used)
- [Shared Components](#-shared-components)
- [Getting Started](#-getting-started)
- [Application Navigation](#%EF%B8%8F-application-navigation)
- [Project Goals](#-project-goals)
- [Author](#-author)

---

## 📸 Screenshots

### 🏠 Main Menu & Exit

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Main Menu</strong><br>
      <img src="project-screenshots/Contacts_Screens/01_Main_Menue_Screen.png" alt="Main Menu" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Goodbye Screen</strong><br>
      <img src="project-screenshots/Goodbye_Screen.png" alt="Goodbye Screen" width="100%">
    </td>
  </tr>
</table>

<details>
<summary><strong>👥 Contacts Management</strong> (click to expand)</summary>

<br>

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Contacts Menu</strong><br>
      <img src="project-screenshots/Contacts_Screens/02_Contacts_Menue_Screen.png" alt="Contacts Menu" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>All Contacts</strong><br>
      <img src="project-screenshots/Contacts_Screens/03_All_Contacts_Screen.png" alt="All Contacts" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Find Contact — Country Exists</strong><br>
      <img src="project-screenshots/Contacts_Screens/04_Find_Contact_Screen_Country_Exist.png" alt="Find Contact - Country Exists" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Find Contact — Country Does Not Exist</strong><br>
      <img src="project-screenshots/Contacts_Screens/05_Find_Contact_Screen_Country_Not_Exist.png" alt="Find Contact - Country Does Not Exist" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Add New Contact</strong><br>
      <img src="project-screenshots/Contacts_Screens/06_Add_New_Contact_Screen.png" alt="Add New Contact" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Update Contact</strong><br>
      <img src="project-screenshots/Contacts_Screens/07_Update_Contact_Screen.png" alt="Update Contact" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Delete Contact</strong><br>
      <img src="project-screenshots/Contacts_Screens/08_Delete_Contact_Screen.png" alt="Delete Contact" width="100%">
    </td>
    <td align="center" width="50%">
      <em>Contact workflows</em><br>
      List, find, add, update, and delete contacts.
    </td>
  </tr>
</table>

</details>

<details>
<summary><strong>🌍 Countries Management</strong> (click to expand)</summary>

<br>

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Countries Menu</strong><br>
      <img src="project-screenshots/Countries_Screens/01_Countries_Menu_Screen.png" alt="Countries Menu" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>All Countries</strong><br>
      <img src="project-screenshots/Countries_Screens/02_List_All_Countries_Screen.png" alt="All Countries" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Find Country by ID — Found</strong><br>
      <img src="project-screenshots/Countries_Screens/03_Find_Country_By_ID_Screen_Exist.png" alt="Find Country by ID - Found" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Find Country by ID — Not Found</strong><br>
      <img src="project-screenshots/Countries_Screens/04_Find_Country_By_ID_Screen_Not_Exist.png" alt="Find Country by ID - Not Found" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Find Country by Name — Found</strong><br>
      <img src="project-screenshots/Countries_Screens/05_Find_Country_By_Name_Screen_Exist.png" alt="Find Country by Name - Found" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Find Country by Name — Not Found</strong><br>
      <img src="project-screenshots/Countries_Screens/06_Find_Country_By_Name_Screen_Not_Exist.png" alt="Find Country by Name - Not Found" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Add New Country</strong><br>
      <img src="project-screenshots/Countries_Screens/07_Add_New_Country_Screen.png" alt="Add New Country" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Prevent Duplicate Country</strong><br>
      <img src="project-screenshots/Countries_Screens/08_Try_Adding_Exist_Country.png" alt="Duplicate Country Validation" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Update Country</strong><br>
      <img src="project-screenshots/Countries_Screens/09_Update_Country_Screen.png" alt="Update Country" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Delete Country</strong><br>
      <img src="project-screenshots/Countries_Screens/10_Delete_Country_Screen.png" alt="Delete Country" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Check Whether a Country Exists</strong><br>
      <img src="project-screenshots/Countries_Screens/11_Check_If_Country_Exist_Screen.png" alt="Check Country Existence Menu" width="100%">
    </td>
    <td align="center" width="50%">
      <strong>Check Country by ID</strong><br>
      <img src="project-screenshots/Countries_Screens/12_Check_If_Country_Exist_By_ID_Screen.png" alt="Check Country by ID" width="100%">
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>Check Country by Name</strong><br>
      <img src="project-screenshots/Countries_Screens/13_Check_If_Country_Exist_By_Name_Screen.png" alt="Check Country by Name" width="100%">
    </td>
    <td align="center" width="50%">
      <em>Country workflows</em><br>
      List, search, add, update, delete, and check country existence.
    </td>
  </tr>
</table>

</details>

---

## ✨ Features

### 👥 Contact Management

| Feature            | Description                                                            |
| ------------------ | ---------------------------------------------------------------------- |
| **List Contacts**  | Display all contacts in a formatted table with a total count.          |
| **Find Contact**   | Search for a contact by ID and display its details.                    |
| **Add Contact**    | Create a contact with personal details and an existing country.        |
| **Update Contact** | Edit contact information; press **Enter** to keep the current value.   |
| **Delete Contact** | Display the selected contact and ask for confirmation before deletion. |

### 🌍 Country Management

| Feature             | Description                                                        |
| ------------------- | ------------------------------------------------------------------ |
| **List Countries**  | Display all countries in a formatted table with a total count.     |
| **Find by ID**      | Search for a country using its ID.                                 |
| **Find by Name**    | Search for a country using its name.                               |
| **Add Country**     | Add a country with duplicate-name checking and name normalization. |
| **Update Country**  | Edit an existing country's information.                            |
| **Delete Country**  | Ask for confirmation before deleting a country.                    |
| **Check Existence** | Check whether a country exists by ID or name.                      |

### 🧭 Console Experience & Input Validation

- Keyboard-driven navigation through menus and submenus.
- Shared screen headers, cards, and feedback messages.
- Numeric input validation with range checking.
- Required text input validation and trimming.
- Update prompts that keep the current value when **Enter** is pressed.
- Available-country listing when assigning a country to a contact.
- Confirmation prompts before add, update, and delete operations.
- Colored success and error messages.
- Fixed-width table output with long values truncated for readability.
- Country names normalized to Title Case and country codes stored in uppercase.

---

## 🏗️ Architecture

The solution follows a **3-Layer Architecture**, separating the application's responsibilities into three independent projects.

```text
                      User
                       │
                       ▼
┌──────────────────────────────────────────┐
│            Presentation Layer            │
│                                          │
│   ContactsConsoleApp-PresentationLayer   │
│   • Console Screens                      │
│   • clsScreen                            │
│   • clsUtilities                         │
└──────────────────────────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────┐
│              Business Layer              │
│                                          │
│   ContactsBusinessLayer                  │
│   • Contact                              │
│   • Country                              │
└──────────────────────────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────┐
│            Data Access Layer             │
│                                          │
│   ContactsDataAccessLayer                │
│   • ContactData                          │
│   • CountryData                          │
│   • ContactDataAccessSettings            │
└──────────────────────────────────────────┘
                       │
                       ▼
                   Database
```

| Layer            | Project                                | Responsibility                                                                                                     |
| ---------------- | -------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| **Presentation** | `ContactsConsoleApp-PresentationLayer` | Console UI, user input, navigation, shared screen components. Talks to the Business Layer.                         |
| **Business**     | `ContactsBusinessLayer`                | `Contact` and `Country` classes. Acts as the intermediary between Presentation and Data Access.                    |
| **Data Access**  | `ContactsDataAccessLayer`              | `ContactData`, `CountryData`, and `ContactDataAccessSettings`. Provides database operations to the Business Layer. |

---

## 📁 Project Structure

The repository contains the complete solution and all three projects in one place.

```text
Contacts-Management-System/
│
├── Contacts-Project.slnx
├── README.md
├── .gitignore
│
├── ContactsConsoleApp-PresentationLayer/
│   ├── App.config
│   ├── Program.cs
│   ├── clsMainMenuScreen.cs
│   ├── clsScreen.cs
│   ├── clsUtilities.cs
│   ├── ContactsConsoleApp-PresentationLayer.csproj
│   │
│   ├── Contacts-Screens/
│   │   ├── clsContactsScreen.cs
│   │   ├── clsListAllContactsScreen.cs
│   │   ├── clsFindContactScreen.cs
│   │   ├── clsAddNewContact.cs
│   │   ├── clsUpdateContactScreen.cs
│   │   └── clsDeleteContactScreen.cs
│   │
│   ├── Countries-Screens/
│   │   ├── clsCountriesScreen.cs
│   │   ├── clsListAllCountriesScreen.cs
│   │   ├── clsFindCountryScreen.cs
│   │   ├── clsAddNewCountry.cs
│   │   ├── clsUpdateCountryScreen.cs
│   │   ├── clsDeleteCountryScreen.cs
│   │   └── clsCheckCountryExistScreen.cs
│   │
│   └── Properties/
│       └── AssemblyInfo.cs
│
├── ContactsBusinessLayer/
│   ├── Contact.cs
│   ├── Country.cs
│   ├── ContactsBusinessLayer.csproj
│   └── Properties/
│       └── AssemblyInfo.cs
│
├── ContactsDataAccessLayer/
│   ├── ContactData.cs
│   ├── ContactDataAccessSettings.cs
│   ├── CountryData.cs
│   ├── ContactsDataAccessLayer.csproj
│   └── Properties/
│       └── AssemblyInfo.cs
│
└── project-screenshots/
    ├── Goodbye_Screen.png
    ├── Contacts_Screens/      (8 screenshots)
    └── Countries_Screens/     (13 screenshots)
```

> **Note:** Build output folders such as `bin/` and `obj/` are excluded from version control through `.gitignore`.

---

## 🧰 Technologies Used

| Technology              | Usage                                           |
| ----------------------- | ----------------------------------------------- |
| **C#**                  | Application programming language                |
| **.NET Framework 4.8**  | Target framework                                |
| **Console Application** | Keyboard-driven user interface                  |
| **SQL Server**          | Database platform used by the data-access layer |
| **Visual Studio**       | Development environment                         |
| **Git & GitHub**        | Version control and source code hosting         |

---

## 🧩 Shared Components

The Presentation Layer uses shared classes to reduce code duplication and keep the console experience consistent.

### `clsUtilities`

| Method                          | Responsibility                                                      |
| ------------------------------- | ------------------------------------------------------------------- |
| `ReadInt(min, max, message)`    | Reads an integer and repeats until it is valid and within range.    |
| `ReadUserInput(message)`        | Reads required text, trims it, and rejects empty input.             |
| `ReadOrKeep(message, original)` | Lets the user keep the existing value by pressing Enter.            |
| `Confirm(action)`               | Reads a yes/no confirmation (`y`, `yes`, `n`, or `no`).             |
| `NormalizeName(name)`           | Trims a name and converts it to Title Case.                         |
| `Truncate(text, maxLength)`     | Shortens long text for table display.                               |
| `Tabs(n)`                       | Returns a string containing the requested number of tab characters. |

### `clsScreen`

Reusable presentation methods shared across screens:

- `DrawHeaderScreen`
- `PrintCountryCard`
- `PrintCountry`
- `PrintCountriesList`
- `PrintContactCard`
- `ShowSuccess`
- `ShowError`

---

## 🚀 Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio with **.NET Framework 4.8** development support.
- SQL Server installation and the database required by the application.
- The complete repository, including all three referenced projects.

### 1. Clone the Repository

```bash
git clone https://github.com/ahmed-aboalazayem/Contacts-Management-System.git
```

### 2. Open the Solution

Open the solution file:

```text
Contacts-Project.slnx
```

Make sure Visual Studio loads all three projects successfully.

### 3. Configure the Database

Configure the database and the connection settings required by the Data Access Layer before running any database operation.

### 4. Build the Solution

1. Open the **Build** menu.
2. Select **Rebuild Solution**.
3. Make sure the build completes successfully.

### 5. Run the Application

1. Right-click `ContactsConsoleApp-PresentationLayer` in Solution Explorer.
2. Select **Set as Startup Project**.
3. Press **Ctrl + F5** to run.

---

## 🗺️ Application Navigation

```text
Main Menu
│
├── [1] Manage Contacts
│   ├── [1] List All Contacts
│   ├── [2] Find Contact (by ID)
│   ├── [3] Add New Contact
│   ├── [4] Update Contact
│   ├── [5] Delete Contact
│   └── [0] Back To Main Menu
│
├── [2] Manage Countries
│   ├── [1] List All Countries
│   ├── [2] Find Country By ID
│   ├── [3] Find Country By Name
│   ├── [4] Add New Country
│   ├── [5] Update Country
│   ├── [6] Delete Country
│   ├── [7] Check If Country Exists
│   └── [0] Back To Main Menu
│
└── [0] Exit
```

---

## 🎯 Project Goals

This project is a practical exercise in:

- Building a menu-driven C# console application.
- Applying a **3-Layer Architecture**.
- Separating presentation logic from business logic and data access.
- Organizing code into focused classes and responsibilities.
- Reusing shared methods and components.
- Validating user input and handling confirmations.
- Creating a consistent and readable console user experience.

---

## 👨‍💻 Author

**Ahmed Aboalazayem**

- GitHub: [@ahmed-aboalazayem](https://github.com/ahmed-aboalazayem)

---

<div align="center">

**⭐ If you find this project useful, consider giving it a star!**

</div>
