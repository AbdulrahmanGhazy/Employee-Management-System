using System;

namespace EmployeeManagementApp
{
    public class HourlyEmployee : Employee
    {
        public double HoursWorked { get; set; }
        public double Rate { get; set; }

        public HourlyEmployee(int id, string name, string phone, string email, Department department, string ssn, double hoursWorked, double rate)
            : base(id, name, phone, email, department, ssn)
        {
            Rate = rate;
            HoursWorked = hoursWorked;
        }

        public override double Pay()
        {
            return Rate * HoursWorked;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Type: Hourly | Rate: {Rate:C} | Hours: {HoursWorked} | Pay: {Pay():C}");
        }

        public void AddHours(double hours)
        {
            HoursWorked += hours;
        }
    }
}
