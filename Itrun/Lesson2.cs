using System;
using System.Collections.Generic;
using System.Text;

namespace Itrun;
public static class Lesson2
{
    public static void ClassWork()
    {
        /*
        string Name = "Shukrulloh";
        int age = 22;
        double height = 1.7;
        bool isStudent  = true;

        Console.WriteLine($"My name is {Name}.");
        Console.WriteLine($"I am {age} y.o.");
        Console.WriteLine($"I am {height}m tall.");
        Console.WriteLine($"Am I student: {isStudent}.");
        
        Console.WriteLine();
        double a = 13.515505;
        Console.WriteLine($"{a:F1}"); // 13.5
        Console.WriteLine($"{a:F2}"); // 13.51
        Console.WriteLine($"{a:F3}"); // 13.516 происходит округление как Round
        Math.Round(a); // Округление по математическим правилам
        Console.WriteLine(Math.Ceiling(a)); // Округление вверх 14
        Console.WriteLine(Math.Floor(a)); // Округление вниз 13


        decimal x = 0.1m;
        decimal y = 0.2m;
        double x1 = 0.1;
        double y1 = 0.2;
        float x2 = 0.1f;
        float y2 = 0.2f;
        Console.WriteLine(x + y);   // 0.3 (decimal: точен для десятичных дробей, подходит для денег)
        Console.WriteLine(x1 + y1); // 0.30000000000000004 (double: небольшая погрешность, зато быстро)
        Console.WriteLine(x2 + y2); // 0.3 (float: точность ещё ниже, зато занимает меньше памяти)

        string Input = "1";
        if (int.TryParse(Input, out int arg))
        {
            Console.WriteLine(int.Parse(Input));
        }
        else
        {
            Console.WriteLine("Raqam nest!");
        }
        */
    }

    public static void HomeWork()
    {
        // Prices
        int BreadPrice = 3;
        int MilkPrice = 12;
        decimal DiscountPercent = 10m;
        decimal Discount = 0m;

        // Input
        Console.Write("Номи Шумо?: ");
        string CustomerName = Console.ReadLine();
        Console.Write("Чанто Нон?: ");
        int BreadCount = int.Parse(Console.ReadLine());
        Console.Write("Чанто Шир?: ");
        int MilkCount = int.Parse(Console.ReadLine());

        // Total & Discount
        decimal Total = BreadCount * BreadPrice + MilkCount * MilkPrice;
        if (Total >= 1000)
        {
            Discount = Total * (DiscountPercent / 100);
            Total -= Discount;
        }

        // is enough?
        Console.WriteLine($"Аз Шумо: {Total}");
        Console.Write("Чан пул медихед: ");
        decimal CustomerPay = decimal.Parse(Console.ReadLine());
        bool IsEnoughMoney = false;

        // Receipt
        if (CustomerPay >= Total)
        {
            IsEnoughMoney = true;
            Console.WriteLine("========== Receipt ==========");
            Console.WriteLine($"Customer: {CustomerName}");
            Console.WriteLine($"Bread: {BreadPrice} x {BreadCount} = {BreadCount * BreadPrice}");
            Console.WriteLine($"Milk: {MilkPrice} x {MilkCount} = {MilkCount * MilkPrice}");
            Console.WriteLine($"Discount: {Discount}");
            Console.WriteLine($"Total: {Total}");
            Console.WriteLine($"To pay: {CustomerPay}");
            Console.WriteLine($"EnoughMoney: {IsEnoughMoney}");
            Console.WriteLine($"Change: {CustomerPay - Total}");
            Console.WriteLine("==============================");
        }
        else
        {
            Console.WriteLine("Пул нарасид!");
        }
    }
}
