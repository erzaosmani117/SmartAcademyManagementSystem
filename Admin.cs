using SmartAcademyManagementSystem.DataAccess;
using System;
using System.Collections.Generic;

namespace SmartAcademyManagementSystem
{
    class Admin : Users
    {
        public Admin(int id, string firstName, string lastName, string email, string password)
            : base(id, firstName, lastName, email, password, "admin") { }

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
                Console.WriteLine("1. ➕ Create Course");
                Console.WriteLine("2. 👥 View All Users");
                Console.WriteLine("3. 🚪 Logout");
                Console.WriteLine();
                Console.Write("➜ Choose option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateCourse();
                        break;
                    case "2":
                        ViewAllUsers();
                        break;
                    case "3":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public void CreateCourse()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════╗");
                Console.WriteLine("║       ➕ CREATE NEW COURSE     ║");
                Console.WriteLine("╚════════════════════════════════╝");
                Console.WriteLine();

                Console.Write("Course Title: ");
                string title = Console.ReadLine();

                decimal price;
                while (true)
                {
                    Console.Write("Course Price (€): ");
                    string input = Console.ReadLine();
                    if (decimal.TryParse(input, out price)) break;
                    Console.WriteLine("Invalid price. Please enter a valid decimal number.");
                }

                // Insert into DB
                CourseRepository repo = new CourseRepository();
                repo.AddCourse(title, price);

                Console.WriteLine($"✅ Course '{title}' created successfully!");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to create course: {ex.Message}");
                Console.ReadKey();
            }
        }

        public void ViewAllUsers()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════╗");
                Console.WriteLine("║        👥 ALL USERS        ║");
                Console.WriteLine("╚════════════════════════════╝");
                Console.WriteLine();

                UserRepository userRepo = new UserRepository();
                var usersFromDb = userRepo.GetAllUsers();

                if (usersFromDb.Count == 0)
                {
                    Console.WriteLine("No users found in the system.");
                }
                else
                {
                    foreach (var user in usersFromDb)
                    {
                        Console.WriteLine($"ID: {user.UserId} | Name: {user.FirstName} {user.LastName} | Email: {user.Email} | Role: {user.Role}");
                    }
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error retrieving users: {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}
