using System;

namespace EmployeeManagementApp
{
    public class CommissionEmployee : Employee
    {
        public double Target { get; set; }
        public CommissionEmployee(int id, string name, string phone, string email, Department department, string ssn, double target)
            : base(id, name, phone, email, department, ssn)
        {
            Target = target;
        }

        public override double Pay()
        {
            return 0.05 * Target;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Type: Commission | Target: {Target:C} | Pay (5%): {Pay():C}");
        }
    }
}
