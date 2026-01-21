using System;

namespace SmartAcademyManagementSystem
{
    abstract class Users
    {
        public int UserId { get; private set; }
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }
        public string Email { get; protected set; }
        public string Password { get; private set; } // keep as plain text
        public string Role { get; protected set; }
        public bool IsActive { get; protected set; }

        protected Users(int userId, string firstName, string lastName, string email, string password, string role)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            SetEmail(email);
            SetPassword(password); // now just stores the plain password
            Role = role;
            IsActive = true;
        }

        // Simple password setter
        protected void SetPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 1)
                throw new ArgumentException("Password cannot be empty.");

            Password = password; // store plain text
        }

        // Verify password
        protected bool VerifyPassword(string inputPassword)
        {
            return Password == inputPassword; // plain comparison
        }

        // Remove hash getters and static verify
        public string GetPassword() => Password;

        protected void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format.");
            Email = email;
        }

        public virtual void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║        👤 USER MENU        ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("┌──────────────────────────┐");
            Console.WriteLine("│  ► 1. 👁️ View Profile    │");
            Console.WriteLine("│    2. 🚪 Logout          │");
            Console.WriteLine("└──────────────────────────┘");
            Console.WriteLine();
        }
    }
}
