using System;
using System.Collections.Generic;

namespace EmployeeManagementApp
{
    public class Staff
    {
        private List<StaffMember> members { get; set; }

        public int Count => members.Count;

        public Staff()
        {
            members = new List<StaffMember>();
        }

        public void Add(StaffMember member)
        {
            members.Add(member);
            Console.WriteLine("Member added successfully!");
        }

        public StaffMember GetMemberById(int id)
        {
            foreach (StaffMember member in members)
            {
                if (member.ID == id) return member;
            }
            return null;
        }

        public bool DeleteMember(int id)
        {
            StaffMember member = GetMemberById(id);
            if (member != null)
            {
                members.Remove(member);
                return true;
            }
            return false;
        }

        public double CalcPayRoll()
        {
            double total = 0;
            foreach (StaffMember member in members)
            {
                total += member.Pay();
            }
            return total;
        }

        public void ShowAll()
        {
            if (members.Count == 0)
            {
                Console.WriteLine("No staff members available.");
                return;
            }

            foreach (StaffMember member in members)
            {
                member.Print();
            }
        }

        public List<StaffMember> Search(string keyWord)
        {
            List<StaffMember> matched = new List<StaffMember>();
            foreach (StaffMember member in members)
            {
                if (member.Name.ToLower().Contains(keyWord.ToLower()) || member.ID.ToString() == keyWord)
                {
                    matched.Add(member);
                }
            }
            return matched;
        }
    }
}
