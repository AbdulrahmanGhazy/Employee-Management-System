using System;
using System.Collections.Generic;

namespace EmployeeManagementApp
{
    class Program
    {
        static List<Department> Departments = new List<Department>();
        static Staff staffManager = new Staff();
        static List<Project> projects = new List<Project>();

        static Department FindDepartmentById(int id)
        {
            foreach (Department department in Departments)
            {
                if (department.DepartID == id) return department;
            }
            return null;
        }

        static Project FindProjectById(int id)
        {
            foreach (Project project in projects)
            {
                if (project.ID == id) return project;
            }
            return null;
        }

        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("   STAFF & PROJECT SYSTEM MENU   ");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Department Management");
                Console.WriteLine("2. Staff Management");
                Console.WriteLine("3. Project Management");
                Console.WriteLine("4. Exit");
                Console.Write("Select Section (1-4): ");

                switch (Console.ReadLine())
                {
                    case "1": DepartmentMenu(); break;
                    case "2": StaffMenu(); break;
                    case "3": ProjectMenu(); break;
                    case "4": exit = true; break;
                    default: Console.WriteLine("Invalid choice. Try again."); break;
                }
            }
        }

        static void DepartmentMenu()
        {
            Console.WriteLine("\n--- Department Options ---");
            Console.WriteLine("1. Add New Department");
            Console.WriteLine("2. Print All Departments");
            Console.Write("Enter choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter Department ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Enter Department Name: ");
                    string name = Console.ReadLine();
                    Departments.Add(new Department(id, name));
                    Console.WriteLine("Department added!");
                    break;

                case "2":
                    Console.WriteLine("\n--- Departments ---");
                    if (Departments.Count == 0) Console.WriteLine("No departments found.");
                    foreach (Department department in Departments)
                    {
                        department.PrintDetails();
                    }
                    break;
            }
        }

        static void StaffMenu()
        {
            Console.WriteLine("\n--- Staff Options ---");
            Console.WriteLine("1. Add New Members");
            Console.WriteLine("2. Print All Members");
            Console.WriteLine("3. Calculate Payroll");
            Console.WriteLine("4. Delete Member");
            Console.Write("Enter choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddStaffMemberUI();
                    break;

                case "2":
                    staffManager.ShowAll();
                    break;

                case "3":
                    Console.WriteLine($"\nTotal Payroll Cost for All Staff: {staffManager.CalcPayRoll():C}");
                    break;

                case "4":
                    Console.Write("Enter Member ID to delete: ");
                    int delId = int.Parse(Console.ReadLine());
                    if (staffManager.DeleteMember(delId))
                        Console.WriteLine("Member deleted successfully!");
                    else
                        Console.WriteLine("Member not found.");
                    break;
            }
        }

        static void AddStaffMemberUI()
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Department ID: ");
            int deptId = int.Parse(Console.ReadLine());
            Department dept = FindDepartmentById(deptId);
            if (dept == null)
            {
                Console.WriteLine("Error: Department not found! Cannot add staff member without a valid department.");
                return;
            }

            Console.WriteLine("\nSelect Member Type:");
            Console.WriteLine("1. Volunteer");
            Console.WriteLine("2. Hourly Employee");
            Console.WriteLine("3. Salary Employee");
            Console.WriteLine("4. Executive Employee");
            Console.WriteLine("5. Commission Employee");
            Console.Write("Type choice: ");
            string type = Console.ReadLine();

            if (type == "1")
            {
                Console.Write("Enter Amount Value: ");
                double val = double.Parse(Console.ReadLine());
                staffManager.Add(new Volunteer(id, name, phone, email, dept, val));
                return;
            }

            Console.Write("Enter SSN: ");
            string ssn = Console.ReadLine();

            switch (type)
            {
                case "2":
                    Console.Write("Enter Hourly Rate: ");
                    double rate = double.Parse(Console.ReadLine());
                    Console.Write("Enter Hours Worked: ");
                    double hours = double.Parse(Console.ReadLine());
                    staffManager.Add(new HourlyEmployee(id, name, phone, email, dept, ssn, hours, rate));
                    break;

                case "3":
                    Console.Write("Enter Salary: ");
                    double sal = double.Parse(Console.ReadLine());
                    staffManager.Add(new SalariedEmployee(id, name, phone, email, dept, ssn, sal));
                    break;

                case "4":
                    Console.Write("Enter Salary: ");
                    double execSal = double.Parse(Console.ReadLine());
                    Console.Write("Enter Bonus: ");
                    double bonus = double.Parse(Console.ReadLine());
                    staffManager.Add(new ExecutiveEmployee(id, name, phone, email, dept, ssn, execSal, bonus));
                    break;

                case "5":
                    Console.Write("Enter Target Amount: ");
                    double target = double.Parse(Console.ReadLine());
                    staffManager.Add(new CommissionEmployee(id, name, phone, email, dept, ssn, target));
                    break;

                default:
                    Console.WriteLine("Invalid member type selected.");
                    break;
            }
        }

        static void ProjectMenu()
        {
            Console.WriteLine("\n--- Project Options ---");
            Console.WriteLine("1. Add New Project");
            Console.WriteLine("2. Print All Projects");
            Console.WriteLine("3. Add Budget to Existing Project");
            Console.WriteLine("4. Increase Budget to Existing Project");
            Console.Write("Enter choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter Project ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Enter Location: ");
                    string loc = Console.ReadLine();
                    Console.Write("Enter Current Cost: ");
                    double cost = double.Parse(Console.ReadLine());

                    Console.Write("Enter Manager Employee ID: ");
                    int mgrId = int.Parse(Console.ReadLine());

                    StaffMember mgr = staffManager.GetMemberById(mgrId);
                    if (mgr is Employee emp)
                    {
                        projects.Add(new Project(id, loc, cost, emp));
                        Console.WriteLine("Project added successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Employee not found or specified member is a Volunteer (Manager must be an Employee).");
                    }
                    break;

                case "2":
                    if (projects.Count == 0) Console.WriteLine("No projects found.");
                    foreach (Project p in projects)
                    {
                        p.PrintDetails();
                    }
                    break;

                case "3":
                    Console.Write("Project Id: ");
                    int projId = int.Parse(Console.ReadLine());
                    Project project = FindProjectById(projId);
                    if (project == null)
                    {
                        Console.WriteLine("Project not found.");
                    }
                    else
                    {
                        Console.Write("Budget ID: ");
                        int bId = int.Parse(Console.ReadLine());
                        Console.Write("Budget Value: ");
                        double bVal = double.Parse(Console.ReadLine());
                        project.AddBudget(new Budget(bId, bVal));
                        Console.WriteLine("Budget added to project.");
                    }
                    break;

                case "4":
                    Console.Write("Project Id: ");
                    int pIncId = int.Parse(Console.ReadLine());
                    Project pInc = FindProjectById(pIncId);
                    if (pInc != null)
                    {
                        Console.Write("Budget Id: ");
                        int budId = int.Parse(Console.ReadLine());
                        Budget b = pInc.GetBudgetById(budId);
                        if (b != null)
                        {
                            Console.Write("Budget adds value: ");
                            double incVal = double.Parse(Console.ReadLine());
                            b.IncreaseBudget(incVal);
                            Console.WriteLine("Budget increased successfully.");
                        }
                        else Console.WriteLine("Budget ID not found in this project.");
                    }
                    else Console.WriteLine("Project not found.");
                    break;
            }
        }
    }
}
