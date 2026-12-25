using System;

namespace EmployeeManagementApp
{
    public class Volunteer : StaffMember
    {
        public double AmountValue { get; set; }

        public Volunteer(int id, string name, string phone, string email, Department department, double amountValue)
            : base(id, name, phone, email, department)
        {
            AmountValue = amountValue;
        }

        public override double Pay()
        {
            return AmountValue;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Type: Volunteer | Pay: {Pay():C}");
        }
    }
}
