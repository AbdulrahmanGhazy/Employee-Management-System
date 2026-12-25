using System;

namespace EmployeeManagementApp
{
    public class SalariedEmployee : Employee
    {
        public double Salary { get; set; }

        public SalariedEmployee(int id, string name, string phone, string email, Department department, string ssn, double salary)
            : base(id, name, phone, email, department, ssn)
        {
            Salary = salary;
        }

        public override double Pay()
        {
            return Salary;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Type: Salaried | Salary: {Salary:C}");
        }
    }
}
