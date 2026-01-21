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
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ An error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to return to main menu.");
                    Console.ReadKey();
                }
            }
        }

        // Masked password input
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
            try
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

                // Validate email using Users logic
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
            catch (ArgumentException argEx)
            {
                Console.WriteLine($"⚠️ {argEx.Message}");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ An unexpected error occurred: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void CreateStudent(string firstName, string lastName, string email, string password)
        {
            try
            {
                Console.Write("Address: ");
                string address = Console.ReadLine();

                DateTime? birthDate = null;
                Console.Write("Birth date (yyyy-mm-dd) or leave empty: ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && DateTime.TryParse(input, out DateTime parsedDate))
                    birthDate = parsedDate;

                DateTime enrollmentDate = DateTime.Now;

                Student student = new Student(
                    nextUserId++,
                    firstName,
                    lastName,
                    email,
                    password,
                    address,
                    birthDate,
                    enrollmentDate
                );

                users.Add(student);

                UserRepository userRepo = new UserRepository();
                userRepo.AddUser(student);

                Console.WriteLine($"Student account created successfully! ID: {student.UserId}");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to create student: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void CreateInstructor(string firstName, string lastName, string email, string password)
        {
            try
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

                decimal salary;
                while (!decimal.TryParse(Console.ReadLine(), out salary))
                    Console.WriteLine("Invalid number. Enter a valid salary.");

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

                users.Add(instructor);

                UserRepository userRepo = new UserRepository();
                userRepo.AddUser(instructor);

                Console.WriteLine($"Instructor account created successfully! ID: {instructor.UserId}");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to create instructor: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void CreateAdmin(string firstName, string lastName, string email, string password)
        {
            try
            {
                Admin admin = new Admin(
                    nextUserId++,
                    firstName,
                    lastName,
                    email,
                    password
                );

                users.Add(admin);

                UserRepository userRepo = new UserRepository();
                userRepo.AddUser(admin);

                Console.WriteLine("Admin account created successfully!");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Failed to create admin: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void Login()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("╔═══════════════════════════════╗");
                Console.WriteLine("║           🔐LOGIN             ║");
                Console.WriteLine("╚═══════════════════════════════╝");

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Password: ");
                string password = ReadPassword();

                UserRepository userRepo = new UserRepository();
                Users loggedInUser = userRepo.GetUserByEmailPassword(email, password);

                if (loggedInUser == null)
                {
                    Console.WriteLine("Invalid email or password.");
                    Console.WriteLine("Press any key to return to main menu.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Welcome {loggedInUser.FirstName}!");
                Console.ReadKey();

                loggedInUser.ShowMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Login failed: {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}
