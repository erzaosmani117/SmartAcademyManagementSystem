using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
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
        //protected- makes the password less visible
        protected string Password { get; private set; }
        public string Role { get; protected set; }
        public bool IsActive { get; protected set; }

        protected Users(int userId, string firstName, string lastName, string email, string password, string role)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            SetEmail(email);
            SetPassword(password); //hashing happens here
            Role = role;
            IsActive = true;
        }

        //password logic belongs inside user
        protected void SetPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters.");

            Password = HashPassword(plainPassword);
        }

        protected bool VerifyPassword(string inputPassword)
        {
            return Password == HashPassword(inputPassword);
        }

        // Static version for DB login check
       
        public static bool VerifyPasswordStatic(string inputPassword, string storedHashedPassword)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(inputPassword);
                byte[] hash = sha.ComputeHash(bytes);
                string hashString = Convert.ToBase64String(hash);
                return hashString == storedHashedPassword;
            }
        }
        public string GetHashedPassword()
        {
            return Password; // hashed already, safe to expose for DB
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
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

