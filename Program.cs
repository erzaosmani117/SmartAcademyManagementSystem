using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {

                Console.WriteLine("===================================");
                Console.WriteLine("  SMART ACADEMY MANAGEMENT SYSTEM  ");
                Console.WriteLine("===================================");
                Console.WriteLine("1. About Academy (View Courses)");
                Console.WriteLine("2. Create Account");
                Console.WriteLine("3. Login");
                Console.WriteLine("4. Exit");
                Console.WriteLine("-----------------------------------");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        //e therrasim metoden qe shfaq courses psh ShowCourses();
                        break;
                    case "2":
                        //e therrasim metoden CreateAccount();
                        break;
                    case "3":
                        //e therrasim metoden Login();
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


    }
}
