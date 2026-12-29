using System;
using System.Collections.Generic;
using System.Text;

namespace Itrun
{
    public static class Lesson3
    {
        public static void ClassWork()
        {
            // Знаем что не может быть null
            // decimal salary = decimal.Parse(Console.ReadLine()!);

            // If / else
            Console.WriteLine("tj=1, en=2, ru=2");
            try
            {
                int result = int.Parse(Console.ReadLine()!);
                // int result;
                // int.TryParse(Console.ReadLine(), out result);

                if (result == 1) Console.WriteLine("Assalomu Aleykum");
                else if (result == 2) Console.WriteLine("Hello");
                else if (result == 3) Console.WriteLine("Privet");
                else Console.WriteLine("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            // Примеры
            string? UserName = null;
            string check = UserName ?? "Guest";
            Console.WriteLine(check == "Guest" ? "No username" : check);
        }

        public static void Tickets()
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            if (age < 7) Console.WriteLine("Free");
            else if (age <= 17) Console.WriteLine("Child ticket");
            else Console.WriteLine("Adult ticket");
         }

        public static void Weekday()
        {
            Console.Write("Enter a number (1-7): ");
            int? day = int.Parse(Console.ReadLine()!);
            
            if (day is null) return;
                
            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
                default:
                    Console.WriteLine("Wrong number");
                    break;
            }
        }

        public static void Calculator()
        {
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine()!);

            Console.Write("Enter a sign (+, -, *, /): ");
            string? sign = Console.ReadLine();

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine()!);

            if (sign == "+")
                Console.WriteLine("Result: " + (num1 + num2));
            
            else if (sign == "-")
                Console.WriteLine("Result: " + (num1 - num2));
            
            else if (sign == "*")
                Console.WriteLine("Result: " + (num1 * num2));
            
            else if (sign == "/")
            {
                if (num2 != 0) Console.WriteLine("Result: " + (num1 / num2));
                else Console.WriteLine("Cannot divide by 0");
            }
            else
                Console.WriteLine("Error");
        }

        public static void Login()
        {
            Console.Write("Enter username: ");
            string? username = Console.ReadLine();

            Console.Write("Enter password: ");
            string? password = Console.ReadLine();

            if (username == "admin" && password == "1234")
            {
                Console.WriteLine("Welcome");
            }
            else
            {
                Console.WriteLine("Wrong name or password");
            }
        }
        public static void HomeWork()
        {
            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Count: ");
            int count = int.Parse(Console.ReadLine());
            Console.Write("Pay with (1 or 2): ");
            int pay = int.Parse(Console.ReadLine());

            if (count <= 0)
                Console.WriteLine("Wrong count");
            else
            {
                decimal total = price * count;
                decimal discount = 0m;

                if (total > 500)
                {
                    discount = total * 10 / 100;
                }

                string payment;
                switch (pay)
                {
                    case 1:
                        payment = "Cash";
                        break;
                    case 2:
                        payment = "Card";
                        break;
                    default:
                        payment = "Unknown";
                        break;
                }

                Console.WriteLine($"Total: {total:F2}");
                Console.WriteLine($"Discount: {discount:F2}");
                Console.WriteLine($"To pay: {total - discount:F2}");
                Console.WriteLine($"Payment: {payment}");
            }
        }
    }
}
