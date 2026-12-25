using System;

namespace EmployeeManagementApp
{
    public class Budget
    {
        public int ID { get; set; }
        public double Value { get; set; }

        public Budget(int id, double value)
        {
            ID = id;
            Value = value;
        }

        public void IncreaseBudget(double amount)
        {
            Value += amount;
        }
    }
}
