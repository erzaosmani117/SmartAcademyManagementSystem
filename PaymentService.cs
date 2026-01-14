using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartAcademyManagementSystem
{
    static class PaymentService
    {
        public static string ChoosePaymentMethod(decimal amount)
        {
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║       💳 PAYMENT MENU      ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine($"Amount to pay: {amount}€");
            Console.WriteLine();
            Console.WriteLine("┌──────────────────────────┐");
            Console.WriteLine("│  ► 1. 💳 Credit Card     │");
            Console.WriteLine("│    2. 💵 Cash            │");
            Console.WriteLine("│    0. ❌ Cancel          │");
            Console.WriteLine("└──────────────────────────┘");
            Console.WriteLine();
            Console.Write("➜ Choose option: ");
            string choice = Console.ReadLine();
            string paymentMethod;

            switch (choice)
            {
                case "1":
                    paymentMethod = "Credit Card";
                    break;
                case "2":
                    paymentMethod = "Cash";
                    break;
                case "0":
                    return null;
                default:
                    paymentMethod = "Invalid choice";
                    break;
            }

            return paymentMethod;
        }

    }

}
