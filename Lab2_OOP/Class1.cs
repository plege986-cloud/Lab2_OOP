using System;

namespace Lab2_OOP
{
    internal class Class1
    {
        public static void Run()
        {
            Console.Write("Введіть рік: ");

            if (!int.TryParse(Console.ReadLine(), out int year)
                || year <= 0)
            {
                Console.WriteLine("Некоректний рік!");
                return;
            }

            if (year % 400 == 0 ||
                (year % 4 == 0 && year % 100 != 0))
            {
                Console.WriteLine("Рік високосний");
            }
            else
            {
                Console.WriteLine("Рік не високосний");
            }
        }
    }
}