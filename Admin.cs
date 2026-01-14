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
            string password)
            : base(id, firstName, lastName, email, password, "Admin")
        {

        }



        public override void ShowMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════╗");
                Console.WriteLine("║        🛡️ ADMIN MENU       ║");
                Console.WriteLine("╚════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("┌──────────────────────────┐");
                Console.WriteLine("│  ► 1. ➕ Create Course   │");
                Console.WriteLine("│    2. 👥 View All Users  │");
                Console.WriteLine("│    3. 🚪 Logout          │");
                Console.WriteLine("└──────────────────────────┘");
                Console.WriteLine();
                Console.Write("➜ Choose option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateCourse();
                        break;
                    case "2":
                        ViewAllUsers(Program.users); // pass the main users list
                        break;
                    case "3":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        public void CreateCourse()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║       ➕ CREATE NEW COURSE     ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.WriteLine();    

            Console.Write("Course Title: ");
            string title = Console.ReadLine();

            Console.Write("Course Price (€): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Invalid price.");
                Console.ReadKey();
                return;
            }

            // Generate ID automatically (max existing + 1)
            int newId = 1;
            if (CourseService.Courses.Count > 0)
                newId = CourseService.Courses.Max(c => c.CourseId) + 1;

            Courses newCourse = new Courses(newId, title, price);
            CourseService.Courses.Add(newCourse);

            Console.WriteLine($"Course '{title}' created successfully with ID {newId}!");
            Console.ReadKey();
        }

        public void ViewAllUsers(List<Users> users)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║        👥 ALL USERS        ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.WriteLine();

            if (users.Count == 0)
            {
                Console.WriteLine("User does not exist");
            }
            else
            {
                foreach(var user in users)
                {
                    Console.WriteLine($"ID: {user.UserId}: FirstName: {user.FirstName} LastName: {user.LastName} - email: {user.Email}");
                }
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
