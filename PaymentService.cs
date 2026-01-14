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
            Console.WriteLine($"Amount: {amount}€");
            Console.WriteLine("1. Credit Card");
            Console.WriteLine("2. PayPal");
            Console.WriteLine("3. Cash");
            Console.WriteLine("0. Cancel");

            string choice = Console.ReadLine();
            string paymentMethod;

            switch (choice)
            {
                case "1":
                    paymentMethod = "Credit Card";
                    break;
                case "2":
                    paymentMethod = "PayPal";
                    break;
                case "3":
                    paymentMethod = "Cash";
                    break;
                case "0":
                    paymentMethod = "Cancelled";
                    break;
                default:
                    paymentMethod = "Invalid choice";
                    break;
            }

            return paymentMethod;
        }

    }

}
