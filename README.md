# Employee-Management-System

A C# Console-Based Employee Management System designed using Object-Oriented Programming (OOP) principles, focusing on clean code, modular design, and efficient employee data management.

## Features

- **Department Management**: Add new departments and list all departments.
- **Staff Management**:
  - Add staff members assigned to a department:
    - Volunteer
    - Hourly Employee (`Rate * HoursWorked`)
    - Salaried Employee (`Salary`)
    - Executive Employee (`Salary + Bonus`)
    - Commission Employee (`5%` of `Target`)
  - View all staff members
  - Calculate total payroll across all staff
  - Delete a staff member by ID
- **Project Management**:
  - Add new projects managed by an employee (volunteers cannot be managers)
  - View all projects and their budget breakdowns
  - Add budgets to existing projects
  - Increase an existing project budget

## Class Structure

```text
StaffMember (abstract)
├── Volunteer
└── Employee (abstract)
    ├── HourlyEmployee
    ├── SalariedEmployee
    ├── ExecutiveEmployee
    └── CommissionEmployee

Department
Staff (manages List<StaffMember>)
Project (assigned to an Employee manager and List<Budget>)
Budget
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (or Visual Studio 2022 with .NET desktop development workload)

### Run from Visual Studio

1. Open `EmployeeManagementApp.sln` in Visual Studio.
2. Press `F5` (or click **Start**) to build and run.

### Run from CLI

```bash
dotnet run --project EmployeeManagementApp/EmployeeManagementApp.csproj
```
