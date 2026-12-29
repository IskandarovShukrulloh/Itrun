using System;
using System.Collections.Generic;
using System.Text;

namespace Itrun
{
    public enum BankPaymentMethod
    {
        DC,
        Eskhata,
        Alif,
        Amonat
    }
    public static class Lesson4
    {
        public static void ClassWork()
        {
            BankPaymentMethod paymentMethod = (BankPaymentMethod) 3;
            Console.WriteLine(paymentMethod); // Amonat

            int a = Random.Shared.Next(1, 7);
            int b = Random.Shared.Next(1, 7);

            Console.WriteLine($"Dice: {a} and {b}");
            Console.WriteLine($"Total: {a + b}");

            if (a == b)
            {
                Console.WriteLine("Double!");
            }
        } 

        public static void GuessGame()
        {
            Random r = new Random();
            int number = r.Next(1, 10001);
            Console.WriteLine("I thought of a number between 1 and 10000. Can you guess it?");
            Console.WriteLine("You give me a number, I tell you if it's higher or lower.");

            Console.Write("Your first shot: ");
            int guess = int.Parse(Console.ReadLine());

            while (guess != number)
            {
                if (guess < number)
                    Console.WriteLine("Higher!");
                else
                    Console.WriteLine("Lower!");
                
                Console.Write("Try again: ");
                guess = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Congratulations! You guessed the number.");
        }

        public static void Kassa()
        {
            decimal total = 0m;
            int items = 0;
            string? code = "";

            while (code != "0")
            {
                Console.Write("Scan: ");
                code = Console.ReadLine();

                if (code == "111")
                {
                    total += 3.50m; items++;
                }
                else if (code == "222")
                {
                    total += 12.00m; items++;
                }
                else if (code == "333")
                {
                    total += 5.00m; items++;
                }
                else
                {
                    if (code != "0") Console.WriteLine("Not Found!");
                }
            }

            Console.WriteLine($"Items: {items}");
            Console.WriteLine($"Total: {total}");
        }

        public static void HomeWork()
        {
        
        }
    }
}
