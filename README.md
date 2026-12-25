<div align="center">

# Employee Management System

**A modular C# (.NET 9.0) console application for managing departments, staff payroll, projects, and budgets — built on core Object-Oriented Programming principles.**

![C#](https://img.shields.io/badge/C%23-13-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/App-Console-informational?style=flat-square)
![Architecture](https://img.shields.io/badge/Design-OOP-blue?style=flat-square)

[Features](#-features) • [Architecture](#-architecture) • [Project Structure](#-project-structure) • [Getting Started](#-getting-started) • [Usage](#-usage) • [Roadmap](#-roadmap)

</div>

---

## Overview

**Employee Management System** (`EmployeeManagementApp`) is a structured, menu-driven C# console application designed to model real-world organizational operations. It demonstrates clean OOP practices — **abstraction**, **inheritance**, **polymorphism**, and **encapsulation** — across three integrated modules: **Departments**, **Staff & Payroll**, and **Projects & Budgets**.

---

## ✨ Features

### Department Management
- Create departments with a unique ID and name
- List all registered departments

### Staff & Payroll Management
- Register five distinct staff types linked to an existing department
- Display formatted records for all staff members (including type-specific details)
- Calculate total organizational payroll polymorphically via `StaffMember.Pay()`
- Remove staff members by ID

### Project & Budget Management
- Create projects with location, current cost, and an assigned manager
  - Enforces business rule: **only an `Employee` can manage a project** (volunteers are rejected)
- Assign multiple budget entries to any project
- Increment existing budget allocations by project ID and budget ID
- View detailed project summaries with full budget breakdowns

### Staff Types & Payroll Rules

| Type | Base Class | Compensation Formula | Extra Attributes |
| :--- | :--- | :--- | :--- |
| **Volunteer** | `StaffMember` | `AmountValue` | `AmountValue` |
| **Hourly Employee** | `Employee` | `Rate × HoursWorked` | `SSN`, `Rate`, `HoursWorked` |
| **Salaried Employee** | `Employee` | `Salary` | `SSN`, `Salary` |
| **Executive Employee** | `Employee` | `Salary + Bonus` | `SSN`, `Salary`, `Bonus` |
| **Commission Employee** | `Employee` | `0.05 × Target` (5%) | `SSN`, `Target` |

---

## 🏗 Architecture

The application centers on an abstract `StaffMember` hierarchy, enabling `Staff.CalcPayRoll()` and `Staff.ShowAll()` to operate uniformly across all member types through polymorphism.

```mermaid
classDiagram
    class StaffMember {
        <<abstract>>
        +int ID
        +string Name
        +string Phone
        +string Email
        +Department Department
        +Print() void
        +Pay()* double
    }

    class Volunteer {
        +double AmountValue
        +Pay() double
        +Print() void
    }

    class Employee {
        <<abstract>>
        +string SSN
        +Print() void
    }

    class HourlyEmployee {
        +double HoursWorked
        +double Rate
        +Pay() double
        +Print() void
        +AddHours(double hours) void
    }

    class SalariedEmployee {
        +double Salary
        +Pay() double
        +Print() void
    }

    class ExecutiveEmployee {
        +double Salary
        +double Bonus
        +Pay() double
        +Print() void
    }

    class CommissionEmployee {
        +double Target
        +Pay() double
        +Print() void
    }

    class Department {
        +int DepartID
        +string DepartName
        +PrintDetails() void
    }

    class Staff {
        -List~StaffMember~ members
        +int Count
        +Add(StaffMember) void
        +GetMemberById(int) StaffMember
        +DeleteMember(int) bool
        +CalcPayRoll() double
        +ShowAll() void
        +Search(string) List~StaffMember~
    }

    class Project {
        +int ID
        +string Location
        +Employee Manager
        +double CurrentCost
        +List~Budget~ BudgetList
        +AddBudget(Budget) void
        +GetTotalBudget() double
        +GetBudgetById(int) Budget
        +PrintDetails() void
    }

    class Budget {
        +int ID
        +double Value
        +IncreaseBudget(double amount) void
    }

    StaffMember <|-- Volunteer
    StaffMember <|-- Employee
    Employee <|-- HourlyEmployee
    Employee <|-- SalariedEmployee
    Employee <|-- ExecutiveEmployee
    Employee <|-- CommissionEmployee
    StaffMember --> Department : belongs to
    Staff o-- StaffMember : manages
    Project --> Employee : managed by
    Project *-- Budget : tracks
```

### OOP Principles Applied
- **Abstraction:** `StaffMember` and `Employee` define shared contracts (`Pay()` is abstract).
- **Inheritance:** Specialized employee roles and volunteers extend the base hierarchy without duplicating common fields.
- **Polymorphism:** `CalcPayRoll()` and `ShowAll()` invoke overridden `Pay()` and `Print()` implementations dynamically at runtime.
- **Encapsulation:** `Staff` encapsulates the internal `List<StaffMember>` collection and exposes dedicated management methods.

---

## 📁 Project Structure

```text
Employee-Management-System/
├── EmployeeManagementApp.sln
├── .gitignore
├── README.md
└── EmployeeManagementApp/
    ├── EmployeeManagementApp.csproj   # .NET 9.0 Console App configuration
    ├── Program.cs                     # Interactive CLI menu & workflows
    ├── Department.cs                  # Department model
    ├── Staff.cs                       # Staff collection & payroll manager
    ├── StaffMember.cs                 # Abstract base class for all staff
    ├── Volunteer.cs                   # Volunteer implementation
    ├── Employee.cs                    # Abstract base class for paid employees
    ├── HourlyEmployee.cs              # Hourly wage employee
    ├── SalariedEmployee.cs            # Fixed-salary employee
    ├── ExecutiveEmployee.cs           # Salaried employee with bonus
    ├── CommissionEmployee.cs          # Target-based commission employee
    ├── Project.cs                     # Project model with manager & budgets
    └── Budget.cs                      # Project budget entry
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- Visual Studio 2022 (v17.x) with the **.NET desktop development** workload *(optional)*

### Clone the Repository

```bash
git clone https://github.com/AbdulrahmanGhazy/Employee-Management-System.git
cd Employee-Management-System
```

### Run with Visual Studio
1. Open `EmployeeManagementApp.sln` in Visual Studio.
2. Press `F5` (or click **Start**) to build and launch the console application.

### Run with .NET CLI

```bash
dotnet build
dotnet run --project EmployeeManagementApp/EmployeeManagementApp.csproj
```

---

## 💻 Usage

When launched, the main menu provides access to all three modules:

```text
=================================
   STAFF & PROJECT SYSTEM MENU
=================================
1. Department Management
2. Staff Management
3. Project Management
4. Exit
Select Section (1-4):
```

### Menu Reference

| Section | Available Operations |
| :--- | :--- |
| **1. Department Management** | `1` Add New Department • `2` Print All Departments |
| **2. Staff Management** | `1` Add New Members • `2` Print All Members • `3` Calculate Payroll • `4` Delete Member |
| **3. Project Management** | `1` Add New Project • `2` Print All Projects • `3` Add Budget to Project • `4` Increase Existing Budget |
| **4. Exit** | Close the application |

> **Recommended Workflow:** Create a **Department** first, then add **Staff Members** (referencing that Department ID), and finally create **Projects** assigned to an existing **Employee** ID.

---

## 🗺 Roadmap

Potential enhancements for future versions:
- [ ] Expose existing helper methods in the console menu (`Staff.Search`, `HourlyEmployee.AddHours`, and `Project.GetTotalBudget`)
- [ ] Add input validation (`TryParse`) and duplicate ID checks to prevent runtime exceptions
- [ ] Persist departments, staff, and projects to JSON files or a database
- [ ] Update and delete operations for departments and projects
- [ ] Add unit tests (xUnit / NUnit) for payroll and budget calculations
- [ ] Add a `LICENSE` file

---

## 👤 Author

**Abdulrahman Ghazy** — [@AbdulrahmanGhazy](https://github.com/AbdulrahmanGhazy)

If you found this project useful, feel free to give it a ⭐ on GitHub!
