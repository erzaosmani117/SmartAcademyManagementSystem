using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    abstract class Users
    {
        public int UserId { get; private set; }
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }
        public string Email { get; protected set; }
        public string Password { get; protected set; }
        public string Role { get; protected set; }
        public bool IsActive { get; protected set; }

        protected Users(int userId, string firstName, string lastName, string email, string password, string role)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            Role = role;
            IsActive = true;
        }
        public virtual void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║        👤 USER MENU        ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("┌──────────────────────────┐");
            Console.WriteLine("│  ► 1. 👁️ View Profile    │");
            Console.WriteLine("│    2. 🚪 Logout          │");
            Console.WriteLine("└──────────────────────────┘");
            Console.WriteLine();
        }
    }
}

