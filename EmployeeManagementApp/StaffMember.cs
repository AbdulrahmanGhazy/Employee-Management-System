using System;

namespace EmployeeManagementApp
{
    public abstract class StaffMember
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Department Department { get; set; }

        public StaffMember(int id, string name, string phone, string email, Department department)
        {
            ID = id;
            Name = name;
            Phone = phone;
            Email = email;
            Department = department;
        }

        public virtual void Print()
        {
            Console.Write($"ID: {ID} | Name: {Name} | Phone: {Phone} | Email: {Email} | Dept: {(Department != null ? Department.DepartName : "N/A")}");
        }
        public abstract double Pay();
    }
}
