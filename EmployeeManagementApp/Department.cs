using System;

namespace EmployeeManagementApp
{
    public class Department
    {
        public int DepartID { get; set; }
        public string DepartName { get; set; }

        public Department(int departID, string departName)
        {
            DepartID = departID;
            DepartName = departName;
        }

        public void PrintDetails()
        {
            Console.WriteLine($"[Department ID: {DepartID}] Name: {DepartName}");
        }
    }
}
