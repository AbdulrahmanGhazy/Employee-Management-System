using System;

namespace EmployeeManagementApp
{
    public abstract class Employee : StaffMember
    {
        public string SSN { get; set; }

        public Employee(int id, string name, string phone, string email, Department department, string ssn)
            : base(id, name, phone, email, department)
        {
            SSN = ssn;
        }

        public override void Print()
        {
            base.Print();
            Console.Write($" | SSN: {SSN}");
        }
    }
}
