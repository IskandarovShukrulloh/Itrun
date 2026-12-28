using System;
using System.Collections.Generic;
using System.Text;

namespace Itrun
{
    public static class Lesson2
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

        public static void HomeWork()
        {

        }
    }
}
