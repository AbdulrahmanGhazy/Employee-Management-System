using System;
using System.Collections.Generic;

namespace EmployeeManagementApp
{
    public class Project
    {
        public int ID { get; set; }
        public string Location { get; set; }
        public Employee Manager { get; set; }
        public double CurrentCost { get; set; }
        public List<Budget> BudgetList { get; set; }

        public Project(int id, string location, double currentCost, Employee manager)
        {
            ID = id;
            Location = location;
            Manager = manager;
            CurrentCost = currentCost;
            BudgetList = new List<Budget>();
        }

        public void AddBudget(Budget budget)
        {
            BudgetList.Add(budget);
        }

        public double GetTotalBudget()
        {
            double total = 0;
            foreach (Budget b in BudgetList)
            {
                total += b.Value;
            }
            return total;
        }

        public Budget GetBudgetById(int id)
        {
            foreach (Budget b in BudgetList)
            {
                if (b.ID == id) return b;
            }
            return null;
        }

        public void PrintDetails()
        {
            Console.WriteLine($"ID: {ID} | Location: {Location} | CurrentCost: {CurrentCost:C}");
            Console.WriteLine($"Manager: {(Manager != null ? Manager.Name : "None")}");
            Console.WriteLine("Budgets Breakdown:");
            if (BudgetList.Count == 0)
            {
                Console.WriteLine("  No budgets assigned yet.");
            }
            else
            {
                foreach (var budget in BudgetList)
                {
                    Console.WriteLine($"  - Budget ID: {budget.ID} | Value: {budget.Value:C}");
                }
            }
        }
    }
}
