using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Data;

namespace SmartAcademyManagementSystem
{
    class Instructors : Users
    {
        public string Address { get; private set; }
        public DateTime HireDate { get; private set; }
        public string Specialization { get; private set; }
        public decimal Salary { get; private set; }

        public Instructors(
            int id,
            string firstName,
            string lastName,
            string email,
            string password,
            string address,
            DateTime hireDate,
            string specialization,
            string role,
            decimal salary)
            : base(id, firstName, lastName, email, password,role)
        {
            Role = "Instructor";
            Address = address;
            HireDate = hireDate;
            Specialization = specialization;
            Salary = salary;
        }

        public void GradeStudent()
        {
            Console.WriteLine("Grading student...");
        }

        public override void ShowMenu()
        {
            Console.WriteLine("===== INSTRUCTOR MENU =====");
            Console.WriteLine("1. View Enrollments");
            Console.WriteLine("2. Grade Students");
            Console.WriteLine("3. Logout");
        }
    }
}

