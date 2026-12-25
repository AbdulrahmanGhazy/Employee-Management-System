using System;

namespace EmployeeManagementApp
{
    public class ExecutiveEmployee : Employee
    {
        public double Salary { get; set; }
        public double Bonus { get; set; }

        public ExecutiveEmployee(int id, string name, string phone, string email, Department department, string ssn, double salary, double bonus)
            : base(id, name, phone, email, department, ssn)
        {
            Salary = salary;
            Bonus = bonus;
        }

        public override double Pay()
        {
            return Salary + Bonus;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Type: Executive | Salary: {Salary:C} | Bonus: {Bonus:C} | Pay: {Pay():C}");
        }
    }
}
