using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            Console.Clear();
            while (running)
            {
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
            if (users.Any(u => u.Email == email))
            {
                Console.WriteLine("Email already exists. Try logging in.");
                Console.ReadKey();
                return;
            }

            Console.Write("Password: ");
            string password = Console.ReadLine();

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
                    break;
            }
        }

        static void CreateStudent(string firstName, string lastName, string email, string password)
        {
            Console.Write("Address: ");
            string address = Console.ReadLine();

            DateTime birthDate;

            while (true)
            {
                Console.Write("Birth date (yyyy-mm-dd): ");
                string input = Console.ReadLine();

                try
                {
                    birthDate = DateTime.Parse(input);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format. Please use yyyy-mm-dd.");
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
                birthDate,
                enrollmentDate
            );

            users.Add(student);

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

                try
                {
                    hireDate = DateTime.Parse(input);
                    break; 
                }
                catch (FormatException)
                {
                    Console.WriteLine(" Invalid date format. Please use yyyy-mm-dd.");
                }
            }

            Console.Write("Specialization: ");
            string specialization = Console.ReadLine();

            Console.Write("Salary: ");
            decimal salary = decimal.Parse(Console.ReadLine());

            Instructors instructor = new Instructors(
                nextUserId++,
                firstName,
                lastName,
                email,
                password,
                address,
                hireDate,
                specialization,
                salary);
            users.Add(instructor);

            Console.WriteLine($"Instructor account created successfully!  ID: {instructor.UserId}");
        }

        static void CreateAdmin(string firstName, string lastName, string email, string password)
        {
            Console.WriteLine("Creating admin account...");

           Admin admin = new Admin(
                nextUserId++,
                firstName,
                lastName,
                email,
                password);
            users.Add(admin);
            Console.WriteLine("Admin account created successfully!");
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
            string password = Console.ReadLine();

            Users loggedInUser = null;

            // search user
            foreach (var user in users)
            {
                if (user.Email == email && user.Password == password)
                {
                    loggedInUser = user;
                    break;
                }
            }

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

