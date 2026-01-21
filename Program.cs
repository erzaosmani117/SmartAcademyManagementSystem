using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SmartAcademyManagementSystem.DataAccess; // Make sure this namespace is correct

namespace SmartAcademyManagementSystem
{
    class Program
    {
        public static List<Users> users = new List<Users>();
        static int nextUserId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║        🏛️ SMART ACADEMY SYSTEM             ║");
                Console.WriteLine("║      Management & Learning Platform        ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║    1. 📚 About Academy (View Courses)      ║");
                Console.WriteLine("║    2. ✨ Create Account                    ║");
                Console.WriteLine("║    3. 🔐 Login                             ║");
                Console.WriteLine("║    4. 🚪 Exit                              ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.Write("➜ Choose an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        CourseService.ShowAllCourses();
                        break;
                    case "2":
                        CreateAccount();
                        break;
                    case "3":
                        Login();
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("Exiting application");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        //masked password input:
        static string ReadPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password.ToString();
        }
        static void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════╗");
            Console.WriteLine("║         CREATE ACCOUNT        ║");
            Console.WriteLine("╚═══════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("┌───────────────────────────────┐");
            Console.WriteLine("│  Select account type:         │");
            Console.WriteLine("│───────────────────────────────│");
            Console.WriteLine("│      1. 🎓 Student            │");
            Console.WriteLine("│      2. 🧑‍🏫 Instructor         │");
            Console.WriteLine("│      3. 🛡️ Admin              │");
            Console.WriteLine("└───────────────────────────────┘");
            Console.WriteLine();
            Console.Write("➜ Your choice: ");
            string roleChoice = Console.ReadLine();

            Console.Write("First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            // Check in-memory list for duplicates (optional)
            if (users.Any(u => u.Email == email))
            {
                Console.WriteLine("Email already exists. Try logging in.");
                Console.ReadKey();
                return;
            }

            Console.Write("Password: ");
            string password = ReadPassword();

            switch (roleChoice)
            {
                case "1":
                    CreateStudent(firstName, lastName, email, password);
                    break;

                case "2":
                    CreateInstructor(firstName, lastName, email, password);
                    break;

                case "3":
                    CreateAdmin(firstName, lastName, email, password);
                    break;

                default:
                    Console.WriteLine("Invalid role selection.");
                    Console.ReadKey();
                    break;
            }
        }

        static void CreateStudent(string firstName, string lastName, string email, string password)
        {
            Console.Write("Address: ");
            string address = Console.ReadLine();

            // Allow empty birth date
            DateTime? birthDate = null;
            Console.Write("Birth date (yyyy-mm-dd) or leave empty: ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (DateTime.TryParse(input, out DateTime parsedDate))
                    birthDate = parsedDate;
                else
                {
                    Console.WriteLine("Invalid date format. Birth date will be empty.");
                }
            }

            DateTime enrollmentDate = DateTime.Now;

            Student student = new Student(
                nextUserId++,
                firstName,
                lastName,
                email,
                password,
                address,
                birthDate,       // nullable birth date
                enrollmentDate
            );

            users.Add(student); // optional in-memory storage

            // Insert into database
            UserRepository userRepo = new UserRepository();
            userRepo.AddUser(student);

            Console.WriteLine($"Student account created successfully! ID: {student.UserId}");
            Console.ReadKey();
        }


        static void CreateInstructor(string firstName, string lastName, string email, string password)
        {
            Console.Write("Address: ");
            string address = Console.ReadLine();

            DateTime hireDate;
            while (true)
            {
                Console.Write("Hire date (yyyy-mm-dd): ");
                string input = Console.ReadLine();
                if (DateTime.TryParse(input, out hireDate)) break;
                Console.WriteLine("Invalid date format. Please use yyyy-mm-dd.");
            }

            Console.Write("Specialization: ");
            string specialization = Console.ReadLine();

            Console.Write("Salary: ");
            decimal salary;
            while (!decimal.TryParse(Console.ReadLine(), out salary))
            {
                Console.WriteLine("Invalid number. Enter a valid salary.");
            }

            Instructors instructor = new Instructors(
                nextUserId++,
                firstName,
                lastName,
                email,
                password,
                address,
                hireDate,
                specialization,
                salary
            );

            users.Add(instructor); // optional in-memory storage

            // Insert into database
            UserRepository userRepo = new UserRepository();
            userRepo.AddUser(instructor);

            Console.WriteLine($"Instructor account created successfully! ID: {instructor.UserId}");
            Console.ReadKey();
        }

        static void CreateAdmin(string firstName, string lastName, string email, string password)
        {
            Admin admin = new Admin(
                nextUserId++,
                firstName,
                lastName,
                email,
                password
            );

            users.Add(admin); // optional in-memory storage

            // Insert into database
            UserRepository userRepo = new UserRepository();
            userRepo.AddUser(admin);

            Console.WriteLine("Admin account created successfully!");
            Console.ReadKey();
        }

        static void Login()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════╗");
            Console.WriteLine("║           🔐LOGIN            ║");
            Console.WriteLine("╚═══════════════════════════════╝");

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = ReadPassword();

            // Use the repository to get the user from DB
            UserRepository userRepo = new UserRepository();
            Users loggedInUser = userRepo.GetUserByEmailPassword(email, password);

            if (loggedInUser == null)
            {
                Console.WriteLine("Invalid email or password.");
                Console.WriteLine("Press any key to return to main menu.");
                Console.ReadKey();
                return;
            }

            // SUCCESS
            Console.WriteLine($"Welcome {loggedInUser.FirstName}!");
            Console.ReadKey();

            // POLYMORPHISM HAPPENS HERE
            loggedInUser.ShowMenu();
        }

    }
}
