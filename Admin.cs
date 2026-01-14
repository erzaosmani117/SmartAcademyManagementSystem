using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    class Admin : Users
    {
        public Admin(
            int id,
            string firstName,
            string lastName,
            string email,
            string role,
            string password)
            : base(id, firstName, lastName, email, password,role)
        {
            Role = "Admin";
        }

        public void CreateCourse()
        {
            // logic later
        }

        public override void ShowMenu()
        {
            Console.WriteLine("===== ADMIN MENU =====");
            Console.WriteLine("1. Create Course");
            Console.WriteLine("2. View All Users");
            Console.WriteLine("3. Logout");
        }
    }
}
